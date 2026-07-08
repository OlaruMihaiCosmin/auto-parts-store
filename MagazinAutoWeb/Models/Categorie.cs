using System.Collections.Generic;

namespace MagazinAutoWeb.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public string Descriere { get; set; } = string.Empty;

        // Relație: o categorie are mai multe produse
        public ICollection<Produs> Produse { get; set; } = new List<Produs>();
    }
}