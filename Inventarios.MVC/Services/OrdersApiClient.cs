using System.Net.Http.Json;
using Inventarios.MVC.Models;

namespace Inventarios.MVC.Services
{
    public class OrdersApiClient : IOrdersApiClient
    {
        private readonly HttpClient _httpClient;

        public OrdersApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<OrderViewModel>> GetOrdersAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<OrderViewModel>>("api/orders");
            return result ?? new List<OrderViewModel>();
        }

        public async Task<OrderViewModel?> GetOrderByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/orders/{id}");
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<OrderViewModel>();
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateOrderAsync(OrderCreateViewModel model)
        {
            var dto = new
            {
                items = new[]
                {
                    new {
                        productId = model.SelectedProductId,
                        quantity  = model.Quantity,
                        unitPrice = model.UnitPrice
                    }
                }
            };

            var response = await _httpClient.PostAsJsonAsync("api/orders", dto);

            if (response.IsSuccessStatusCode)
                return (true, null);

            var errorText = await response.Content.ReadAsStringAsync();
            return (false, errorText);
        }

        public async Task<bool> CancelOrderAsync(int id)
        {
            var response = await _httpClient.PostAsync($"api/orders/{id}/cancel", null);
            return response.IsSuccessStatusCode;
        }
    }
}
