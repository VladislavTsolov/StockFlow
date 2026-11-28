using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Models.ViewModels;
using System.Linq;
using StockFlow.Services;
namespace StockFlow.Controllers
{
    public class DeliveriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDeliveryService _deliveryService;

        public DeliveriesController(ApplicationDbContext context, IDeliveryService deliveryService)
        {
            _context = context;
            _deliveryService = deliveryService;
        }
        public async Task<IActionResult> Index()
        {
            var deliveries = await _context.Deliveries.Include(d => d.Supplier).ToListAsync();
            return View(deliveries);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delivery = await _context.Deliveries.Include(d => d.Supplier).FirstOrDefaultAsync(d => d.Id == id);

            if (delivery == null)
            {
                return NotFound();
            }

            var items = await _context.DeliveryItems
                .Include(di => di.Product)
                .Where(di => di.DeliveryId == id)
                .ToListAsync();

            ViewBag.Items = items;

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

            return View("Create", viewModel);
        }
        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDeliveryViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                var products = await _context.Products.ToListAsync();

                viewModel.Products = products.Select(p => new DeliveryProductViewModel
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    Quantity = viewModel.Products?.FirstOrDefault(item => item.ProductId == p.Id)?.Quantity ?? 0
                }).ToList();

                return View(viewModel);
            }

            await _deliveryService.CreateAsync(viewModel);

            return RedirectToAction(nameof(Index));
        }
    }
}