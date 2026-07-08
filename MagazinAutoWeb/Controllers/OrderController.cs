using MagazinAutoWeb.Models;
using MagazinAutoWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MagazinAutoWeb.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        // Statusurile prin care poate trece o comandă
        public static readonly string[] StatusuriPermise = { "În procesare", "Expediată", "Livrată", "Anulată" };

        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Adminul vede toate comenzile, clientul doar comenzile lui
            IEnumerable<Comanda> comenzi;
            if (User.IsInRole("Admin"))
            {
                comenzi = await _orderService.GetAllOrdersAsync();
            }
            else
            {
                var userId = _userManager.GetUserId(User);
                comenzi = await _orderService.GetOrdersByUserAsync(userId!);
            }

            return View(comenzi.OrderByDescending(c => c.DataComanda).ToList());
        }

        // POST: Adminul schimbă statusul unei comenzi
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (StatusuriPermise.Contains(status))
            {
                await _orderService.UpdateStatusAsync(id, status);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
