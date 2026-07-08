using MagazinAutoWeb.Models;
using MagazinAutoWeb.Services;
using MagazinAutoWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MagazinAutoWeb.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private const string CartSessionKey = "CosCumparaturi";

        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CartSessionKey);
            if (cart == null || !cart.Any()) return RedirectToAction("Index", "Catalog");

            // Precompletăm numele din profil, dacă există
            var user = await _userManager.GetUserAsync(User);
            var model = new CheckoutViewModel { NumeClient = user?.NumeComplet ?? string.Empty };

            ViewBag.Cart = cart;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(CheckoutViewModel model)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CartSessionKey);
            var user = await _userManager.GetUserAsync(User);

            if (cart == null || !cart.Any() || user == null) return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                return View("Index", model);
            }

            var comanda = new Comanda
            {
                DataComanda = DateTime.Now,
                Total = cart.Sum(c => c.Total),
                UserId = user.Id,
                NumeClient = model.NumeClient,
                AdresaLivrare = model.AdresaLivrare,
                Telefon = model.Telefon,
                MetodaPlata = model.MetodaPlata,
                Status = "În procesare"
            };

            // Folosim Serviciul, NU Contextul!
            var succes = await _orderService.CreateOrderAsync(comanda, cart);
            if (!succes)
            {
                TempData["CartError"] = "Stocul s-a schimbat între timp și nu mai acoperă coșul tău. Verifică produsele.";
                return RedirectToAction("Index", "Cart");
            }

            HttpContext.Session.Remove(CartSessionKey);
            return View("Success");
        }
    }
}
