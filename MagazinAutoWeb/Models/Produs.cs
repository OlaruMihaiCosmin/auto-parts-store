using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MagazinAutoWeb.Models
{
    public class Produs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele produsului este obligatoriu")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Descriere { get; set; } = string.Empty;

        [Range(0.01, 1000000, ErrorMessage = "Prețul trebuie să fie mai mare decât 0")]
        public decimal Pret { get; set; }

        [Range(0, 100000, ErrorMessage = "Stocul nu poate fi negativ")]
        public int Stoc { get; set; }

        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        public int FurnizorId { get; set; }
        public Furnizor? Furnizor { get; set; }

        public string? ImaginePath { get; set; }

        [NotMapped] // Această proprietate NU se salvează în SQL, o folosim doar în formular
        public IFormFile? ImagineUpload { get; set; }
    }
}
