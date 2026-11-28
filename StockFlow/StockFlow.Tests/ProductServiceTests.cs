using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Services;

namespace StockFlow.Tests
{
    public class ProductServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_AddsProductToDatabase()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Test Category",
                Price = 25,
                QuantityInStock = 10
            };

            await service.CreateAsync(product);

            var result = await context.Products.FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            Assert.Equal(10, result.QuantityInStock);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProducts()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            context.Products.AddRange(
                new Product { Name = "Product 1", Category = "Category", Price = 10, QuantityInStock = 5 },
                new Product { Name = "Product 2", Category = "Category", Price = 20, QuantityInStock = 10 }
            );

            await context.SaveChangesAsync();

            var result = await service.GetAllAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsCorrectProduct()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Test Category",
                Price = 25,
                QuantityInStock = 10
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var result = await service.GetByIdAsync(product.Id);

            Assert.NotNull(result);
            Assert.Equal(product.Name, result.Name);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesProduct()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var product = new Product
            {
                Name = "Old Name",
                Category = "Category",
                Price = 10,
                QuantityInStock = 5
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            product.Name = "Updated Name";

            await service.UpdateAsync(product);

            var result = await context.Products.FindAsync(product.Id);

            Assert.Equal("Updated Name", result!.Name);
        }

        [Fact]
        public async Task DeleteAsync_RemovesProductWithoutHistory()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Category",
                Price = 10,
                QuantityInStock = 5
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var result = await service.DeleteAsync(product.Id);

            Assert.True(result);
            Assert.Null(await context.Products.FindAsync(product.Id));
        }

        [Fact]
        public async Task DeleteAsync_PreventsDeletingProductWithDeliveryHistory()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Category",
                Price = 10,
                QuantityInStock = 5
            };

            var supplier = new Supplier
            {
                CompanyName = "Test Supplier"
            };

            var delivery = new Delivery
            {
                DeliveryDate = DateTime.UtcNow,
                Supplier = supplier
            };

            context.Products.Add(product);
            context.Deliveries.Add(delivery);
            await context.SaveChangesAsync();

            context.DeliveryItems.Add(new DeliveryItem
            {
                ProductId = product.Id,
                DeliveryId = delivery.Id,
                QuantityDelivered = 5
            });

            await context.SaveChangesAsync();

            var result = await service.DeleteAsync(product.Id);

            Assert.False(result);
            Assert.NotNull(await context.Products.FindAsync(product.Id));
        }

        [Fact]
        public async Task DeleteAsync_PreventsDeletingProductWithStockTransactions()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var product = new Product
            {
                Name = "Test Product",
                Category = "Category",
                Price = 10,
                QuantityInStock = 5
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            context.StockTransactions.Add(new StockTransaction
            {
                ProductId = product.Id,
                TransactionType = "Incoming",
                Quantity = 5,
                TransactionDate = DateTime.UtcNow,
                Description = "Test transaction"
            });

            await context.SaveChangesAsync();

            var result = await service.DeleteAsync(product.Id);

            Assert.False(result);
            Assert.NotNull(await context.Products.FindAsync(product.Id));
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalseWhenProductDoesNotExist()
        {
            using var context = CreateContext();
            var service = new ProductService(context);

            var result = await service.DeleteAsync(999);

            Assert.False(result);
            Assert.Empty(context.Products);
        }
    }
}
