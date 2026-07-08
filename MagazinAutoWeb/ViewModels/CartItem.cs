namespace MagazinAutoWeb.ViewModels
{
    public class CartItem
    {
        public int ProdusId { get; set; }
        public string Nume { get; set; } = string.Empty;
        public decimal Pret { get; set; }
        public int Cantitate { get; set; }
        public string? ImaginePath { get; set; }
        public decimal Total => Pret * Cantitate;
    }
}