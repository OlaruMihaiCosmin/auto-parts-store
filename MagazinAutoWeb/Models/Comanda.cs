using System;

namespace MagazinAutoWeb.Models
{
    public class Comanda
    {
        public int Id { get; set; }
        public DateTime DataComanda { get; set; }
        public decimal Total { get; set; }
        public string MetodaPlata { get; set; } = string.Empty;

        // Utilizatorul care a plasat comanda (nullable pentru comenzile vechi)
        public string? UserId { get; set; }

        // Datele de livrare completate la checkout
        public string NumeClient { get; set; } = string.Empty;
        public string AdresaLivrare { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;

        public string Status { get; set; } = "În procesare";
    }
}
