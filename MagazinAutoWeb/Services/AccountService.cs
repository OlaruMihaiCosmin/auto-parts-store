using MagazinAutoWeb.Models;
using Microsoft.AspNetCore.Identity;

namespace MagazinAutoWeb.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterAsync(string email, string password, string nume)
        {
            var user = new ApplicationUser { UserName = email, Email = email, NumeComplet = nume };
            var result = await _userManager.CreateAsync(user, password);

            // Fiecare cont nou primește implicit rolul de Client
            if (result.Succeeded)
                await _userManager.AddToRoleAsync(user, "Client");

            return result;
        }

        public async Task<SignInResult> LoginAsync(string email, string password, bool rememberMe)
        {
            return await _signInManager.PasswordSignInAsync(email, password, rememberMe, false);
        }

        public async Task LogoutAsync() => await _signInManager.SignOutAsync();
    }
}