using MagazinAutoWeb.Models;
using MagazinAutoWeb.Repositories;

namespace MagazinAutoWeb.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Categorie> _categoryRepository;

        // Repository injectat (nu folosim DbContext direct!)
        public CategoryService(IRepository<Categorie> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Categorie>> GetAllCategoriesAsync() => await _categoryRepository.GetAllAsync();
        public async Task<Categorie?> GetCategoryByIdAsync(int id) => await _categoryRepository.GetByIdAsync(id);
        public async Task CreateCategoryAsync(Categorie category) => await _categoryRepository.AddAsync(category);
        public async Task UpdateCategoryAsync(Categorie category) => await _categoryRepository.UpdateAsync(category);
        public async Task DeleteCategoryAsync(int id) => await _categoryRepository.DeleteAsync(id);
    }
}