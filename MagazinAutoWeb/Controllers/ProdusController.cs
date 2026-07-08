using MagazinAutoWeb.Models;
using MagazinAutoWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace MagazinAutoWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProdusController : Controller
    {
        private readonly IProdusService _produsService;
        private readonly ICategoryService _categoryService;
        private readonly IFurnizorService _furnizorService;
        private readonly IImageStorageService _imageStorage;

        // Constructor curat, folosind DOAR servicii, fără Context
        public ProdusController(
            IProdusService produsService,
            ICategoryService categoryService,
            IFurnizorService furnizorService,
            IImageStorageService imageStorage)
        {
            _produsService = produsService;
            _categoryService = categoryService;
            _furnizorService = furnizorService;
            _imageStorage = imageStorage; // Necesar pentru salvarea pozelor pe disc
        }

        // GET: Lista de Produse
        public async Task<IActionResult> Index()
        {
            var produse = await _produsService.GetAllProduseAsync();
            return View(produse);
        }

        // GET: Afișează formularul de creare
        public async Task<IActionResult> Create()
        {
            await IncarcaListeDropdownAsync();
            return View();
        }

        // POST: Salvează produsul nou
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produs produs)
        {
            ModelState.Remove("Categorie");
            ModelState.Remove("Furnizor");

            if (produs.ImagineUpload != null && !_imageStorage.IsValidImage(produs.ImagineUpload, out var eroare))
            {
                ModelState.AddModelError(nameof(produs.ImagineUpload), eroare);
            }

            if (ModelState.IsValid)
            {
                if (produs.ImagineUpload != null)
                {
                    produs.ImaginePath = await _imageStorage.SaveImageAsync(produs.ImagineUpload, "produse");
                }
                else
                {
                    produs.ImaginePath = "/images/product1.jpg"; // Poză default dacă nu încarcă nimic
                }

                await _produsService.CreateProdusAsync(produs);
                return RedirectToAction(nameof(Index));
            }

            await IncarcaListeDropdownAsync(produs);
            return View(produs);
        }

        // GET: Afișează formularul de Editare
        public async Task<IActionResult> Edit(int id)
        {
            var produs = await _produsService.GetProdusByIdAsync(id);
            if (produs == null) return NotFound();

            await IncarcaListeDropdownAsync(produs);
            return View(produs);
        }

        // POST: Salvează modificările editate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Produs produs)
        {
            if (id != produs.Id) return NotFound();

            ModelState.Remove("Categorie");
            ModelState.Remove("Furnizor");

            if (produs.ImagineUpload != null && !_imageStorage.IsValidImage(produs.ImagineUpload, out var eroare))
            {
                ModelState.AddModelError(nameof(produs.ImagineUpload), eroare);
            }

            if (ModelState.IsValid)
            {
                var existingProdus = await _produsService.GetProdusByIdAsync(id);
                if (existingProdus == null) return NotFound();

                // Dacă s-a încărcat o poză nouă la editare
                if (produs.ImagineUpload != null)
                {
                    existingProdus.ImaginePath = await _imageStorage.SaveImageAsync(produs.ImagineUpload, "produse");
                }

                existingProdus.Nume = produs.Nume;
                existingProdus.Descriere = produs.Descriere;
                existingProdus.Pret = produs.Pret;
                existingProdus.Stoc = produs.Stoc;
                existingProdus.CategorieId = produs.CategorieId;
                existingProdus.FurnizorId = produs.FurnizorId;

                await _produsService.UpdateProdusAsync(existingProdus);
                return RedirectToAction(nameof(Index));
            }

            await IncarcaListeDropdownAsync(produs);
            return View(produs);
        }

        // POST: Șterge produsul
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _produsService.DeleteProdusAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Populează dropdown-urile de categorii și furnizori pentru formulare
        private async Task IncarcaListeDropdownAsync(Produs? produs = null)
        {
            ViewBag.Categorii = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Nume", produs?.CategorieId);
            ViewBag.Furnizori = new SelectList(await _furnizorService.GetAllFurnizoriAsync(), "Id", "NumeCompanie", produs?.FurnizorId);
        }
    }
}
