using Orders.Api.Clients;
using Orders.Api.Models;
using Orders.Api.Repositories;

namespace Orders.Api.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IInventoryClient _inventoryClient;

        public OrderService(IOrderRepository repository, IInventoryClient inventoryClient)
        {
            _repository = repository;
            _inventoryClient = inventoryClient;
        }

        public IEnumerable<Order> GetAll()
        {
            return _repository.GetAll();
        }

        public Order? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public async Task<(bool Success, string? ErrorMessage, Order? Order)> CreateOrderAsync(Order order)
        {
            if (order.Items == null || !order.Items.Any())
            {
                return (false, "La orden debe tener al menos un ítem.", null);
            }

            // 1) Verificar stock para TODOS los productos
            foreach (var item in order.Items)
            {
                var hasStock = await _inventoryClient.HasStockAsync(item.ProductId, item.Quantity);
                if (!hasStock)
                {
                    return (false, $"No hay stock suficiente para el producto {item.ProductId}.", null);
                }
            }

            // 2) Reservar stock (restar del inventario)
            foreach (var item in order.Items)
            {
                var reserved = await _inventoryClient.ReserveStockAsync(item.ProductId, item.Quantity);
                if (!reserved)
                {
                    // En un sistema real deberíamos revertir reservas anteriores
                    return (false, $"No se pudo reservar stock para el producto {item.ProductId}.", null);
                }
            }

            // 3) Guardar orden
            var created = _repository.Add(order);

            return (true, null, created);
        }

        public bool CancelOrder(int id)
        {
            var order = _repository.GetById(id);
            if (order == null) return false;
            if (order.Status == OrderStatus.Cancelled) return false;

            // Solo cambiamos el estado (no devolvemos stock por simplicidad)
            order.Status = OrderStatus.Cancelled;
            _repository.Update(order);
            return true;
        }
    }
}
