using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Models.ViewModels;
using StockFlow.Services;


namespace StockFlow.Tests
{
    public class DeliveryServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_CreatesSupplierAndUpdatesStock()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Test Category",
                Price = 25,
                QuantityInStock = 10
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var viewModel = new CreateDeliveryViewModel
            {
                DeliveryDate = DateTime.UtcNow,
                SupplierName = "Test Supplier",
                Notes = "Test delivery",
                Products = new List<DeliveryProductViewModel>
                {
                    new()
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = 5
                    }
                }
            };

            await service.CreateAsync(viewModel);

            var updatedProduct = await context.Products.FindAsync(product.Id);
            var supplier = await context.Suppliers.SingleAsync();
            var delivery = await context.Deliveries
                .Include(d => d.Supplier)
                .SingleAsync();
            var transaction = await context.StockTransactions.SingleAsync();

            Assert.Equal(15, updatedProduct!.QuantityInStock);
            Assert.Equal("Test Supplier", supplier.CompanyName);
            Assert.Equal("Test Supplier", delivery.Supplier.CompanyName);
            Assert.Equal("Incoming", transaction.TransactionType);
            Assert.Equal(5, transaction.Quantity);
            Assert.Equal(1, await context.DeliveryItems.CountAsync());
        }

        [Fact]
        public async Task CreateAsync_ReusesExistingSupplier()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var supplier = new Supplier
            {
                CompanyName = "Existing Supplier"
            };

            var product = new Product
            {
                Name = "Test Product",
                Category = "Test Category",
                Price = 25,
                QuantityInStock = 10
            };

            context.Suppliers.Add(supplier);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var viewModel = new CreateDeliveryViewModel
            {
                DeliveryDate = DateTime.UtcNow,
                SupplierName = "Existing Supplier",
                Products = new List<DeliveryProductViewModel>
                {
                    new()
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = 5
                    }
                }
            };

            await service.CreateAsync(viewModel);

            Assert.Equal(1, await context.Suppliers.CountAsync());

            var delivery = await context.Deliveries
                .Include(d => d.Supplier)
                .SingleAsync();

            Assert.Equal(supplier.Id, delivery.SupplierId);
        }

        [Fact]
        public async Task CreateAsync_ThrowsWhenSupplierNameIsMissing()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var viewModel = new CreateDeliveryViewModel
            {
                SupplierName = " ",
                Products = new List<DeliveryProductViewModel>
                {
                    new()
                    {
                        ProductId = 1,
                        Quantity = 5
                    }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateAsync(viewModel));

            Assert.Empty(context.Deliveries);
            Assert.Empty(context.Suppliers);
        }

        [Fact]
        public async Task CreateAsync_ThrowsWhenNoProductsAreProvided()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var viewModel = new CreateDeliveryViewModel
            {
                SupplierName = "Test Supplier",
                Products = new List<DeliveryProductViewModel>()
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateAsync(viewModel));

            Assert.Empty(context.Deliveries);
            Assert.Empty(context.Suppliers);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task CreateAsync_ThrowsWhenQuantityIsInvalid(int quantity)
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var viewModel = new CreateDeliveryViewModel
            {
                SupplierName = "Test Supplier",
                Products = new List<DeliveryProductViewModel>
                {
                    new()
                    {
                        ProductId = 1,
                        Quantity = quantity
                    }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateAsync(viewModel));

            Assert.Empty(context.Deliveries);
            Assert.Empty(context.Suppliers);
        }

        [Fact]
        public async Task CreateAsync_ThrowsWhenProductDoesNotExist()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var viewModel = new CreateDeliveryViewModel
            {
                SupplierName = "Test Supplier",
                Products = new List<DeliveryProductViewModel>
                {
                    new()
                    {
                        ProductId = 999,
                        Quantity = 5
                    }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateAsync(viewModel));

            Assert.Empty(context.Deliveries);
            Assert.Empty(context.Suppliers);
        }
        [Fact]
        public async Task CreateAsync_ThrowsWhenViewModelIsNull()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => service.CreateAsync(null!));

            Assert.Empty(context.Deliveries);
            Assert.Empty(context.Suppliers);
        }
        [Fact]
        public async Task CreateAsync_ThrowsWhenDeliveryExceedsMaximumStock()
        {
            using var context = CreateContext();
            var service = new DeliveryService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Test Category",
                Price = 25,
                QuantityInStock = int.MaxValue - 2
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var viewModel = new CreateDeliveryViewModel
            {
                SupplierName = "Test Supplier",
                Products = new List<DeliveryProductViewModel>
        {
            new()
            {
                ProductId = product.Id,
                Quantity = 2
            },
            new()
            {
                ProductId = product.Id,
                Quantity = 2
            }
        }
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateAsync(viewModel));

            Assert.Empty(context.Deliveries);
            Assert.Empty(context.Suppliers);
            Assert.Empty(context.StockTransactions);

            var unchangedProduct = await context.Products.FindAsync(product.Id);
            Assert.Equal(int.MaxValue - 2, unchangedProduct!.QuantityInStock);
        }
    }
}
