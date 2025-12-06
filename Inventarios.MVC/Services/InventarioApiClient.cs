using System.Net.Http.Json;
using Inventarios.MVC.Models;

namespace Inventarios.MVC.Services
{
    public class InventarioApiClient : IInventarioApiClient
    {
        private readonly HttpClient _httpClient;

        public InventarioApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductViewModel>> GetProductsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<ProductViewModel>>("api/products");
            return result ?? new List<ProductViewModel>();
        }

        public async Task<ProductViewModel?> GetProductByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/products/{id}");
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<ProductViewModel>();
        }

        public async Task<bool> CreateProductAsync(ProductViewModel model)
        {
            var dto = new
            {
                name = model.Name,
                description = model.Description,
                price = model.Price,
                stock = model.Stock,
                isActive = model.IsActive
            };

            var response = await _httpClient.PostAsJsonAsync("api/products", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateProductAsync(ProductViewModel model)
        {
            var dto = new
            {
                name = model.Name,
                description = model.Description,
                price = model.Price,
                stock = model.Stock,
                isActive = model.IsActive
            };

            var response = await _httpClient.PutAsJsonAsync($"api/products/{model.Id}", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
