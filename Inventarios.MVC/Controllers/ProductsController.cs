using Inventarios.MVC.Models;
using Inventarios.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IInventarioApiClient _inventarioClient;

        public ProductsController(IInventarioApiClient inventarioClient)
        {
            _inventarioClient = inventarioClient;
        }

        // GET: /Products
        public async Task<IActionResult> Index()
        {
            var products = await _inventarioClient.GetProductsAsync();
            return View(products);
        }

        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _inventarioClient.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // GET: /Products/Create
        public IActionResult Create()
        {
            return View(new ProductViewModel { IsActive = true });
        }

        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _inventarioClient.CreateProductAsync(model);
            if (!success)
            {
                ModelState.AddModelError("", "No se pudo crear el producto.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _inventarioClient.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _inventarioClient.UpdateProductAsync(model);
            if (!success)
            {
                ModelState.AddModelError("", "No se pudo actualizar el producto.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
