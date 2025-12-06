using Inventarios.Api.Models;

namespace Inventarios.Api.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        Product Add(Product product);
        void Update(Product product);
        bool Delete(int id);
    }
}
