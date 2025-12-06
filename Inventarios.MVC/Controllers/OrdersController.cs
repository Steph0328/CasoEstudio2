using Inventarios.MVC.Models;
using Inventarios.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios.MVC.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrdersApiClient _ordersClient;
        private readonly IInventarioApiClient _inventarioClient;

        public OrdersController(IOrdersApiClient ordersClient, IInventarioApiClient inventarioClient)
        {
            _ordersClient = ordersClient;
            _inventarioClient = inventarioClient;
        }

        // GET: /Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _ordersClient.GetOrdersAsync();
            return View(orders);
        }

        // GET: /Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _ordersClient.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            return View(order);
        }

        // GET: /Orders/Create
        public async Task<IActionResult> Create()
        {
            var products = await _inventarioClient.GetProductsAsync();

            var vm = new OrderCreateViewModel
            {
                AvailableProducts = products,
                Quantity = 1
            };

            return View(vm);
        }

        // POST: /Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableProducts = await _inventarioClient.GetProductsAsync();
                return View(model);
            }

            // Si el usuario no llenó el UnitPrice, tratamos de traer el del inventario
            if (model.UnitPrice <= 0)
            {
                var product = await _inventarioClient.GetProductByIdAsync(model.SelectedProductId);
                if (product != null)
                {
                    model.UnitPrice = product.Price;
                }
            }

            var result = await _ordersClient.CreateOrderAsync(model);

            if (!result.Success)
            {
                model.AvailableProducts = await _inventarioClient.GetProductsAsync();
                ModelState.AddModelError("", $"No se pudo crear la orden: {result.ErrorMessage}");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Orders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var success = await _ordersClient.CancelOrderAsync(id);
            if (!success)
            {
                TempData["Error"] = "No se pudo cancelar la orden.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
