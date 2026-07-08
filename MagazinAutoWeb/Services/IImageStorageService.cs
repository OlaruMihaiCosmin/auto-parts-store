using Microsoft.AspNetCore.Http;

namespace MagazinAutoWeb.Services
{
    public interface IImageStorageService
    {
        // Verifică extensia și dimensiunea fișierului încărcat
        bool IsValidImage(IFormFile file, out string eroare);

        // Salvează imaginea pe disc și întoarce calea web (ex: /images/produse/abc.jpg)
        Task<string> SaveImageAsync(IFormFile file, string subfolder);
    }
}
