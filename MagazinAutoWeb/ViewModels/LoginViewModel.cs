using System.ComponentModel.DataAnnotations;

namespace MagazinAutoWeb.ViewModels
{
    public class LoginViewModel
    {
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required][DataType(DataType.Password)] public string Parola { get; set; } = string.Empty;
    }
}