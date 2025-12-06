using Inventarios.Api.Models;

namespace Inventarios.Api.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        Product Create(Product product);
        bool Update(Product product);
        bool UpdateStock(int productId, int quantityChange);
        bool HasStock(int productId, int desiredQuantity);
    }
}
