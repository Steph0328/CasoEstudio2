using Microsoft.AspNetCore.Mvc;
using Inventarios.Api.Services;
using Inventarios.Api.Models;
using Inventarios.Api.Dtos;

namespace Inventarios.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        // GET: api/products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            var products = _service.GetAll();
            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _service.GetById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public ActionResult<Product> Create([FromBody] ProductCreateUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                IsActive = dto.IsActive
            };

            var created = _service.Create(product);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/products/5
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] ProductCreateUpdateDto dto)
        {
            var existing = _service.GetById(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.Stock = dto.Stock;
            existing.IsActive = dto.IsActive;

            var success = _service.Update(existing);
            if (!success) return StatusCode(500, "No se pudo actualizar el producto");

            return NoContent();
        }

        // PATCH: api/products/5/stock
        [HttpPatch("{id:int}/stock")]
        public IActionResult UpdateStock(int id, [FromBody] UpdateStockDto dto)
        {
            var success = _service.UpdateStock(id, dto.QuantityChange);
            if (!success) return BadRequest("No se pudo actualizar el stock (producto inexistente o stock negativo).");

            return NoContent();
        }

        // GET: api/products/5/has-stock?quantity=3
        [HttpGet("{id:int}/has-stock")]
        public IActionResult HasStock(int id, [FromQuery] int quantity)
        {
            var hasStock = _service.HasStock(id, quantity);
            return Ok(new { productId = id, quantityRequested = quantity, hasStock });
        }
    }
}
