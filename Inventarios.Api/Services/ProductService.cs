using Inventarios.Api.Models;
using Inventarios.Api.Repositories;

namespace Inventarios.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Product> GetAll()
        {
            return _repository.GetAll();
        }

        public Product? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Product Create(Product product)
        {
            return _repository.Add(product);
        }

        public bool Update(Product product)
        {
            var existing = _repository.GetById(product.Id);
            if (existing == null) return false;

            _repository.Update(product);
            return true;
        }

        public bool UpdateStock(int productId, int quantityChange)
        {
            var product = _repository.GetById(productId);
            if (product == null) return false;

            var newStock = product.Stock + quantityChange;
            if (newStock < 0) return false; // No permitir stock negativo

            product.Stock = newStock;
            _repository.Update(product);

            return true;
        }

        public bool HasStock(int productId, int desiredQuantity)
        {
            var product = _repository.GetById(productId);
            if (product == null) return false;
            if (!product.IsActive) return false;

            return product.Stock >= desiredQuantity;
        }
    }
}
