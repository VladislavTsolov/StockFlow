using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models.ViewModels;
using StockFlow.Services;
using Microsoft.AspNetCore.Authorization;

namespace StockFlow.Controllers
{
    [Authorize]
    public class DeliveriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDeliveryService _deliveryService;

        public DeliveriesController(
            ApplicationDbContext context,
            IDeliveryService deliveryService)
        {
            _context = context;
            _deliveryService = deliveryService;
        }

        public async Task<IActionResult> Index()
        {
            var deliveries = await _context.Deliveries
                .Include(d => d.Supplier)
                .OrderByDescending(d => d.DeliveryDate)
                .ToListAsync();

            return View(deliveries);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var delivery = await _context.Deliveries
                .Include(d => d.Supplier)
                .Include(d => d.DeliveryItems)
                    .ThenInclude(di => di.Product)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (delivery == null)
                return NotFound();

            ViewBag.Items = delivery.DeliveryItems;

            return View(delivery);
        }

        public async Task<IActionResult> Create()
        {
            var products = await _context.Products.ToListAsync();

            var viewModel = new CreateDeliveryViewModel
            {
                DeliveryDate = DateTime.Today,
                Products = products.Select(p => new DeliveryProductViewModel
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    Quantity = 0
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDeliveryViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProductsAsync(viewModel);
                return View(viewModel);
            }

            try
            {
                await _deliveryService.CreateAsync(viewModel);

                TempData["SuccessMessage"] = "Delivery created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await PopulateProductsAsync(viewModel);

                return View(viewModel);
            }
        }

        private async Task PopulateProductsAsync(CreateDeliveryViewModel viewModel)
        {
            var products = await _context.Products.ToListAsync();

            viewModel.Products = products.Select(p => new DeliveryProductViewModel
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Quantity = viewModel.Products?
                    .FirstOrDefault(item => item.ProductId == p.Id)?.Quantity ?? 0
            }).ToList();
        }
    }
}
