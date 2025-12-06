using Inventarios.MVC.Models;

namespace Inventarios.MVC.Services
{
    public interface IOrdersApiClient
    {
        Task<List<OrderViewModel>> GetOrdersAsync();
        Task<OrderViewModel?> GetOrderByIdAsync(int id);
        Task<(bool Success, string? ErrorMessage)> CreateOrderAsync(OrderCreateViewModel model);
        Task<bool> CancelOrderAsync(int id);
    }
}
