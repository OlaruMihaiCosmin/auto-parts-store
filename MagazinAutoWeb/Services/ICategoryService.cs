using MagazinAutoWeb.Models;

namespace MagazinAutoWeb.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Categorie>> GetAllCategoriesAsync();
        Task<Categorie?> GetCategoryByIdAsync(int id);
        Task CreateCategoryAsync(Categorie category);
        Task UpdateCategoryAsync(Categorie category);
        Task DeleteCategoryAsync(int id);
    }
}