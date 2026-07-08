using MagazinAutoWeb.Models;
using MagazinAutoWeb.Services;
using MagazinAutoWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MagazinAutoWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IImageStorageService _imageStorage;

        public AccountController(IAccountService accountService, UserManager<ApplicationUser> userManager, IImageStorageService imageStorage)
        {
            _accountService = accountService;
            _userManager = userManager;
            _imageStorage = imageStorage; // Folosit pentru salvarea pozelor de profil pe disc
        }

        // GET: Afișează pagina de Register
        public IActionResult Register() => View();

        // POST: Procesează înregistrarea
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountService.RegisterAsync(model.Email, model.Parola, model.NumeComplet);
                if (result.Succeeded)
                {
                    // Autentificăm utilizatorul imediat după înregistrare
                    await _accountService.LoginAsync(model.Email, model.Parola, false);
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        // GET: Afișează pagina de Login
        public IActionResult Login() => View();

        // POST: Procesează logarea
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountService.LoginAsync(model.Email, model.Parola, false);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                ModelState.AddModelError(string.Empty, "Email sau parolă incorectă.");
            }
            return View(model);
        }

        // POST: Delogare
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: Afișează pagina de Profil
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var model = new ProfileViewModel
            {
                Email = user.Email!,
                NumeComplet = user.NumeComplet ?? "",
                ProfilPicturePath = user.ProfilPicturePath ?? "/images/profile.jpg"
            };
            return View(model);
        }

        // POST: Salvează modificările din Profil (Nume + Poză)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Validăm imaginea înainte de a salva orice modificare
            if (model.PozaProfil != null && !_imageStorage.IsValidImage(model.PozaProfil, out var eroare))
            {
                ModelState.AddModelError(nameof(model.PozaProfil), eroare);
            }

            if (!ModelState.IsValid)
            {
                model.Email = user.Email!;
                model.ProfilPicturePath = user.ProfilPicturePath ?? "/images/profile.jpg";
                return View(model);
            }

            user.NumeComplet = model.NumeComplet;

            if (model.PozaProfil != null)
            {
                user.ProfilPicturePath = await _imageStorage.SaveImageAsync(model.PozaProfil, "profiles");
            }

            await _userManager.UpdateAsync(user);
            TempData["ProfileSaved"] = "Modificările au fost salvate.";
            return RedirectToAction("Profile");
        }
    }
}
