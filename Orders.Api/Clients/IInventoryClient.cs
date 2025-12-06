namespace Orders.Api.Clients
{
    public interface IInventoryClient
    {
        Task<bool> HasStockAsync(int productId, int quantity);
        Task<bool> ReserveStockAsync(int productId, int quantity);
    }
}
