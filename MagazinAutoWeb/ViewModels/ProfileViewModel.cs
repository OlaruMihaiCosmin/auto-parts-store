using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MagazinAutoWeb.ViewModels
{
    public class ProfileViewModel
    {
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numele este obligatoriu")]
        public string NumeComplet { get; set; } = string.Empty;

        // Pentru încărcarea fișierului
        public IFormFile? PozaProfil { get; set; }

        // Pentru afișarea pozei actuale
        public string? ProfilPicturePath { get; set; }
    }
}