using MagazinAutoWeb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MagazinAutoWeb.Services
{
    public interface IProdusService
    {
        Task<IEnumerable<Produs>> GetAllProduseAsync();
        Task<Produs?> GetProdusByIdAsync(int id);
        Task CreateProdusAsync(Produs produs);
        Task UpdateProdusAsync(Produs produs);
        Task DeleteProdusAsync(int id);
    }
}