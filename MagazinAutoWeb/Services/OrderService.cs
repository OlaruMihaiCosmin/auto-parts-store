using MagazinAutoWeb.Models;
using MagazinAutoWeb.Repositories;
using MagazinAutoWeb.ViewModels;

namespace MagazinAutoWeb.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Comanda> _comandaRepository;
        private readonly IRepository<DetaliiComanda> _detaliiRepository;
        private readonly IRepository<Produs> _produsRepository;

        public OrderService(
            IRepository<Comanda> comandaRepository,
            IRepository<DetaliiComanda> detaliiRepository,
            IRepository<Produs> produsRepository)
        {
            _comandaRepository = comandaRepository;
            _detaliiRepository = detaliiRepository;
            _produsRepository = produsRepository;
        }

        public async Task<bool> CreateOrderAsync(Comanda comanda, List<CartItem> cartItems)
        {
            // Verificăm stocul pentru toate produsele înainte de a salva ceva
            var produseComandate = new List<(Produs Produs, CartItem Item)>();
            foreach (var item in cartItems)
            {
                var produs = await _produsRepository.GetByIdAsync(item.ProdusId);
                if (produs == null || produs.Stoc < item.Cantitate)
                    return false;

                produseComandate.Add((produs, item));
            }

            // Salvăm comanda
            await _comandaRepository.AddAsync(comanda);

            // Salvăm detaliile și scădem stocul
            foreach (var (produs, item) in produseComandate)
            {
                var detaliu = new DetaliiComanda
                {
                    ComandaId = comanda.Id,
                    ProdusId = item.ProdusId,
                    Cantitate = item.Cantitate,
                    PretUnitar = item.Pret
                };
                await _detaliiRepository.AddAsync(detaliu);

                produs.Stoc -= item.Cantitate;
                await _produsRepository.UpdateAsync(produs);
            }

            return true;
        }

        public async Task<IEnumerable<Comanda>> GetAllOrdersAsync() => await _comandaRepository.GetAllAsync();

        public async Task<IEnumerable<Comanda>> GetOrdersByUserAsync(string userId)
            => (await _comandaRepository.GetAllAsync()).Where(c => c.UserId == userId);

        public async Task UpdateStatusAsync(int comandaId, string status)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return;

            comanda.Status = status;
            await _comandaRepository.UpdateAsync(comanda);
        }
    }
}
