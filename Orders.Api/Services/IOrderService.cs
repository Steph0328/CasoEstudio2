using Orders.Api.Models;

namespace Orders.Api.Services
{
    public interface IOrderService
    {
        IEnumerable<Order> GetAll();
        Order? GetById(int id);
        Task<(bool Success, string? ErrorMessage, Order? Order)> CreateOrderAsync(Order order);
        bool CancelOrder(int id);
    }
}
