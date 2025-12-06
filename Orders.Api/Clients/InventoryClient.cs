using System.Net.Http.Json;

namespace Orders.Api.Clients
{
    public class InventoryClient : IInventoryClient
    {
        private readonly HttpClient _httpClient;

        public InventoryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;

            // Puerto de Inventarios.Api (se ve en tu Swagger: https://localhost:44397)
            _httpClient.BaseAddress = new Uri("https://localhost:44397/");
        }


        public async Task<bool> HasStockAsync(int productId, int quantity)
        {
            var response = await _httpClient.GetAsync($"api/products/{productId}/has-stock?quantity={quantity}");
            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<HasStockResponse>();

            return result?.HasStock ?? false;
        }

        public async Task<bool> ReserveStockAsync(int productId, int quantity)
        {
            // Reservar = restar cantidad del stock -> enviamos QuantityChange negativo
            var body = new { QuantityChange = -quantity };

            var response = await _httpClient.PatchAsJsonAsync($"api/products/{productId}/stock", body);

            return response.IsSuccessStatusCode;
        }

        private class HasStockResponse
        {
            public int ProductId { get; set; }
            public int QuantityRequested { get; set; }
            public bool HasStock { get; set; }
        }
    }
}
