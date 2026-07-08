using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace MagazinAutoWeb.Services
{
    public class ImageStorageService : IImageStorageService
    {
        private static readonly string[] ExtensiiPermise = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long DimensiuneMaxima = 5 * 1024 * 1024; // 5 MB

        private readonly IWebHostEnvironment _webHostEnvironment;

        public ImageStorageService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public bool IsValidImage(IFormFile file, out string eroare)
        {
            var extensie = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!ExtensiiPermise.Contains(extensie))
            {
                eroare = "Fișierul trebuie să fie o imagine (jpg, jpeg, png, gif sau webp).";
                return false;
            }
            if (file.Length > DimensiuneMaxima)
            {
                eroare = "Imaginea poate avea maximum 5 MB.";
                return false;
            }
            eroare = string.Empty;
            return true;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string subfolder)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", subfolder);
            Directory.CreateDirectory(uploadsFolder);

            // Numele salvat este generat de server (GUID + extensie), nu preluat de la client
            string extensie = Path.GetExtension(file.FileName).ToLowerInvariant();
            string numeFisier = Guid.NewGuid().ToString("N") + extensie;
            string filePath = Path.Combine(uploadsFolder, numeFisier);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/images/{subfolder}/{numeFisier}";
        }
    }
}
