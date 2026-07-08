using Microsoft.AspNetCore.Mvc;

namespace MagazinAutoWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}