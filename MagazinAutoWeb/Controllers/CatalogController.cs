using MagazinAutoWeb.Models;
using MagazinAutoWeb.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace MagazinAutoWeb.Controllers
{
    public class CatalogController : Controller
    {
        private readonly IProdusService _produsService;
        private readonly ICategoryService _categoryService;

        // Injectăm serviciile pentru a respecta cerința de Business Logic (fără Context direct!)
        public CatalogController(IProdusService produsService, ICategoryService categoryService)
        {
            _produsService = produsService;
            _categoryService = categoryService;
        }

        // GET: /Catalog
        public async Task<IActionResult> Index(int? categoryId, string sortOrder)
        {
            // Salvăm selecțiile curente pentru a le păstra în meniul dropdown din HTML
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentCategory = categoryId;

            // Luăm categoriile pentru dropdown-ul de filtrare
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();

            // Luăm toate produsele prin serviciu
            var produse = await _produsService.GetAllProduseAsync();

            // 1. Aplicăm Filtrarea după Categorie (dacă s-a selectat ceva)
            if (categoryId.HasValue)
            {
                produse = produse.Where(p => p.CategorieId == categoryId.Value);
            }

            // 2. Aplicăm Sortarea (după preț crescător/descrescător sau implicit alfabetic)
            produse = sortOrder switch
            {
                "price_asc" => produse.OrderBy(p => p.Pret),
                "price_desc" => produse.OrderByDescending(p => p.Pret),
                _ => produse.OrderBy(p => p.Nume),
            };

            return View(produse.ToList());
        }

        // GET: /Catalog/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var produs = await _produsService.GetProdusByIdAsync(id);
            if (produs == null) return NotFound();

            return View(produs);
        }
    }
}