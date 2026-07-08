using MagazinAutoWeb.Models;
using MagazinAutoWeb.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MagazinAutoWeb.Services
{
    public class ProdusService : IProdusService
    {
        private readonly IRepository<Produs> _produsRepository;

        // Injectăm repository-ul, NU direct contextul bazei de date!
        public ProdusService(IRepository<Produs> produsRepository)
        {
            _produsRepository = produsRepository;
        }

        public Task<IEnumerable<Produs>> GetAllProduseAsync() => _produsRepository.GetAllAsync();
        public Task<Produs?> GetProdusByIdAsync(int id) => _produsRepository.GetByIdAsync(id);
        public Task CreateProdusAsync(Produs produs) => _produsRepository.AddAsync(produs);
        public Task UpdateProdusAsync(Produs produs) => _produsRepository.UpdateAsync(produs);
        public Task DeleteProdusAsync(int id) => _produsRepository.DeleteAsync(id);
    }
}