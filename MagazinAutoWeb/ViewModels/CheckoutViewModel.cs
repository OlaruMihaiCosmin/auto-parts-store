using System.ComponentModel.DataAnnotations;

namespace MagazinAutoWeb.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Numele este obligatoriu")]
        public string NumeClient { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresa de livrare este obligatorie")]
        public string AdresaLivrare { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numărul de telefon este obligatoriu")]
        [Phone(ErrorMessage = "Număr de telefon invalid")]
        public string Telefon { get; set; } = string.Empty;

        [Required]
        public string MetodaPlata { get; set; } = "Ramburs";
    }
}
