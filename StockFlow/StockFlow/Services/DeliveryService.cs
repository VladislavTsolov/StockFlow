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
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            if (string.IsNullOrWhiteSpace(viewModel.SupplierName))
                throw new ArgumentException("Supplier name is required.");

            if (viewModel.Products == null || !viewModel.Products.Any())
                throw new ArgumentException("A delivery must contain at least one product.");

            if (viewModel.Products.Any(p => p.Quantity <= 0))
                throw new ArgumentException("Product quantities must be greater than zero.");

            var productIds = viewModel.Products.Select(p => p.ProductId).Distinct().ToList();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            if (products.Count != productIds.Count)
                throw new ArgumentException("One or more selected products do not exist.");

            foreach (var group in viewModel.Products.GroupBy(p => p.ProductId))
            {
                var product = products[group.Key];
                var totalQuantity = group.Sum(p => (long)p.Quantity);

                if (totalQuantity > int.MaxValue - (long)product.QuantityInStock)
                    throw new ArgumentException(
                        $"The delivery quantity for '{product.Name}' exceeds the maximum supported stock amount.");
            }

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
                var product = products[item.ProductId];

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
