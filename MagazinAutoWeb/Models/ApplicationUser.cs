using Microsoft.AspNetCore.Identity;

namespace MagazinAutoWeb.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? NumeComplet { get; set; }
        // Stocăm calea către imaginea de profil
        public string? ProfilPicturePath { get; set; }
    }
}