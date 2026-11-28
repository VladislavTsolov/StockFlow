using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Models.ViewModels;
namespace StockFlow.Services

{
    public class DeliveryService : IDeliveryService
    {
        private readonly ApplicationDbContext _context;

        public DeliveryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CreateDeliveryViewModel viewModel)
        {
            var supplierName = viewModel.SupplierName.Trim();

            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.CompanyName == supplierName);

            if (supplier == null)
            {
                supplier = new Supplier
                {
                    CompanyName = supplierName
                };

                _context.Suppliers.Add(supplier);
            }

            var delivery = new Delivery
            {
                DeliveryDate = viewModel.DeliveryDate,
                Supplier = supplier,
                Notes = viewModel.Notes
            };

            _context.Deliveries.Add(delivery);

            foreach (var item in viewModel.Products)
            {
                if (item.Quantity <= 0)
                    continue;

                var product = await _context.Products.FindAsync(item.ProductId);

                if (product == null)
                    continue;

                var deliveryItem = new DeliveryItem
                {
                    Delivery = delivery,
                    ProductId = product.Id,
                    QuantityDelivered = item.Quantity
                };

                _context.DeliveryItems.Add(deliveryItem);

                product.QuantityInStock += item.Quantity;

                var stockTransaction = new StockTransaction
                {
                    ProductId = product.Id,
                    TransactionType = "Incoming",
                    Quantity = item.Quantity,
                    TransactionDate = DateTime.UtcNow,
                    Description = "Stock received through delivery"
                };

                _context.StockTransactions.Add(stockTransaction);
            }

            await _context.SaveChangesAsync();
        }
    }
}
