using MagazinAutoWeb.Models;
using MagazinAutoWeb.ViewModels;

namespace MagazinAutoWeb.Services
{
    public interface IOrderService
    {
        // Întoarce false dacă stocul nu este suficient pentru unul dintre produse
        Task<bool> CreateOrderAsync(Comanda comanda, List<CartItem> cartItems);
        Task<IEnumerable<Comanda>> GetAllOrdersAsync();
        Task<IEnumerable<Comanda>> GetOrdersByUserAsync(string userId);
        Task UpdateStatusAsync(int comandaId, string status);
    }
}
