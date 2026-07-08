namespace MagazinAutoWeb.Models
{
    public class Recenzie
    {
        public int Id { get; set; }
        public int ProdusId { get; set; }
        public Produs? Product { get; set; }

        public string Autor { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public int Nota { get; set; }
    }
}