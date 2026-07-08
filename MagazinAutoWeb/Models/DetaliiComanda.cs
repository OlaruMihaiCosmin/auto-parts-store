namespace MagazinAutoWeb.Models
{
    public class DetaliiComanda
    {
        public int Id { get; set; }
        public int ComandaId { get; set; }
        public Comanda? Comanda { get; set; }

        public int ProdusId { get; set; }
        // Dacă clasa ta se numește Product, folosește "public Product Product { get; set; }"
        public Produs? Produs { get; set; }

        public int Cantitate { get; set; }
        public decimal PretUnitar { get; set; }
    }
}