using Inventarios.MVC.Models;

namespace Inventarios.MVC.Services
{
    public interface IInventarioApiClient
    {
        Task<List<ProductViewModel>> GetProductsAsync();
        Task<ProductViewModel?> GetProductByIdAsync(int id);
        Task<bool> CreateProductAsync(ProductViewModel model);
        Task<bool> UpdateProductAsync(ProductViewModel model);
    }
}
