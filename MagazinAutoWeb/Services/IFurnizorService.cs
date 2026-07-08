using MagazinAutoWeb.Models;

namespace MagazinAutoWeb.Services
{
    public interface IFurnizorService
    {
        Task<IEnumerable<Furnizor>> GetAllFurnizoriAsync();
    }
}