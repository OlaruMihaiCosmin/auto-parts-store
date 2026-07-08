using MagazinAutoWeb.Services;
using MagazinAutoWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MagazinAutoWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly IProdusService _produsService;
        private const string CartSessionKey = "CosCumparaturi";

        public CartController(IProdusService produsService) => _produsService = produsService;

        public IActionResult Index()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int produsId, int cantitate)
        {
            var produs = await _produsService.GetProdusByIdAsync(produsId);
            if (produs == null) return NotFound();

            if (cantitate < 1) cantitate = 1;

            var cart = HttpContext.Session.Get<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProdusId == produsId);

            // Nu permitem în coș mai multe bucăți decât stocul disponibil
            var dejaInCos = item?.Cantitate ?? 0;
            var disponibil = produs.Stoc - dejaInCos;

            if (disponibil <= 0)
            {
                TempData["CartError"] = $"Stoc insuficient pentru \"{produs.Nume}\".";
                return RedirectToAction("Details", "Catalog", new { id = produsId });
            }

            if (cantitate > disponibil)
            {
                cantitate = disponibil;
                TempData["CartInfo"] = $"Am adăugat doar {cantitate} buc. din \"{produs.Nume}\" – atât mai era pe stoc.";
            }

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProdusId = produs.Id,
                    Nume = produs.Nume,
                    Pret = produs.Pret,
                    Cantitate = cantitate,
                    ImaginePath = produs.ImaginePath
                });
            }
            else
            {
                item.Cantitate += cantitate;
            }

            HttpContext.Session.Set(CartSessionKey, cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CartSessionKey);
            if (cart != null)
            {
                cart.RemoveAll(c => c.ProdusId == id);
                HttpContext.Session.Set(CartSessionKey, cart);
            }
            return RedirectToAction("Index");
        }
    }
}
