using MagazinAutoWeb.Models;
using Microsoft.AspNetCore.Identity;

namespace MagazinAutoWeb.Services
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(string email, string password, string nume);
        Task<SignInResult> LoginAsync(string email, string password, bool rememberMe);
        Task LogoutAsync();
    }
}