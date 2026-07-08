using MagazinAutoWeb.Models;
using MagazinAutoWeb.Repositories;

namespace MagazinAutoWeb.Services
{
    public class FurnizorService : IFurnizorService
    {
        private readonly IRepository<Furnizor> _furnizorRepository;
        public FurnizorService(IRepository<Furnizor> furnizorRepository) => _furnizorRepository = furnizorRepository;
        public async Task<IEnumerable<Furnizor>> GetAllFurnizoriAsync() => await _furnizorRepository.GetAllAsync();
    }
}