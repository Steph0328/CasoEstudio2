using Inventarios.Api.Models;

namespace Inventarios.Api.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();
        private int _nextId = 1;

        public InMemoryProductRepository()
        {
            // Datos de ejemplo iniciales
            _products.Add(new Product
            {
                Id = _nextId++,
                Name = "Teclado Mecánico",
                Description = "Teclado mecánico RGB",
                Price = 45000m,
                Stock = 10,
                IsActive = true
            });

            _products.Add(new Product
            {
                Id = _nextId++,
                Name = "Mouse Gamer",
                Description = "Mouse óptico 16000 DPI",
                Price = 25000m,
                Stock = 5,
                IsActive = true
            });
        }

        public IEnumerable<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public Product Add(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return product;
        }

        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing == null) return;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.IsActive = product.IsActive;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            _products.Remove(existing);
            return true;
        }
    }
}
