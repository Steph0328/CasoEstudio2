using Microsoft.AspNetCore.Mvc;
using Orders.Api.Dtos;
using Orders.Api.Models;
using Orders.Api.Services;

namespace Orders.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        // GET: api/orders
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll()
        {
            var orders = _service.GetAll();
            return Ok(orders);
        }

        // GET: api/orders/5
        [HttpGet("{id:int}")]
        public ActionResult<Order> GetById(int id)
        {
            var order = _service.GetById(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<Order>> Create([FromBody] OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("La orden debe tener al menos un ítem.");

            var order = new Order
            {
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Created,
                Items = dto.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            var result = await _service.CreateOrderAsync(order);

            if (!result.Success)
                return BadRequest(result.ErrorMessage);

            return CreatedAtAction(nameof(GetById), new { id = result.Order!.Id }, result.Order);
        }

        // POST: api/orders/5/cancel
        [HttpPost("{id:int}/cancel")]
        public IActionResult Cancel(int id)
        {
            var success = _service.CancelOrder(id);
            if (!success) return BadRequest("No se pudo cancelar la orden (no existe o ya está cancelada).");

            return NoContent();
        }
    }
}
