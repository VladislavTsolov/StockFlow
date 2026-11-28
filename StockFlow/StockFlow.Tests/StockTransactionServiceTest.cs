using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Services;

namespace StockFlow.Tests
{
    public class StockTransactionServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetPagedAsync_ReturnsAllTransactionsWhenTheyFitOnOnePage()
        {
            using var context = CreateContext();

            var product = new Product
            {
                Name = "Keyboard",
                Category = "Electronics",
                Price = 50,
                QuantityInStock = 20
            };

            context.Products.Add(product);

            for (int i = 1; i <= 5; i++)
            {
                context.StockTransactions.Add(new StockTransaction
                {
                    Product = product,
                    TransactionType = "Incoming",
                    Quantity = i,
                    TransactionDate = DateTime.UtcNow.AddMinutes(i)
                });
            }

            await context.SaveChangesAsync();

            var service = new StockTransactionService(context);

            var result = await service.GetPagedAsync(null, null, 1);

            Assert.Equal(5, result.Transactions.Count);
            Assert.Equal(1, result.TotalPages);
            Assert.Equal(1, result.CurrentPage);
        }

        [Fact]
        public async Task GetPagedAsync_PaginatesTransactions()
        {
            using var context = CreateContext();

            var product = new Product
            {
                Name = "Mouse",
                Category = "Electronics",
                Price = 25,
                QuantityInStock = 30
            };

            context.Products.Add(product);

            for (int i = 1; i <= 15; i++)
            {
                context.StockTransactions.Add(new StockTransaction
                {
                    Product = product,
                    TransactionType = "Incoming",
                    Quantity = 1,
                    TransactionDate = DateTime.UtcNow.AddMinutes(i)
                });
            }

            await context.SaveChangesAsync();

            var service = new StockTransactionService(context);

            var result = await service.GetPagedAsync(null, null, 2);

            Assert.Equal(5, result.Transactions.Count);
            Assert.Equal(2, result.TotalPages);
            Assert.Equal(2, result.CurrentPage);
        }

        [Fact]
        public async Task GetPagedAsync_ClampsPageToValidRange()
        {
            using var context = CreateContext();

            var product = new Product
            {
                Name = "Monitor",
                Category = "Electronics",
                Price = 200,
                QuantityInStock = 10
            };

            context.Products.Add(product);

            for (int i = 1; i <= 15; i++)
            {
                context.StockTransactions.Add(new StockTransaction
                {
                    Product = product,
                    TransactionType = "Incoming",
                    Quantity = 1,
                    TransactionDate = DateTime.UtcNow.AddMinutes(i)
                });
            }

            await context.SaveChangesAsync();

            var service = new StockTransactionService(context);

            var result = await service.GetPagedAsync(null, null, 99);

            Assert.Equal(2, result.CurrentPage);
            Assert.Equal(5, result.Transactions.Count);
        }

        [Fact]
        public async Task GetPagedAsync_FiltersByProductName()
        {
            using var context = CreateContext();

            var keyboard = new Product
            {
                Name = "Keyboard",
                Category = "Electronics",
                Price = 50,
                QuantityInStock = 10
            };

            var mouse = new Product
            {
                Name = "Mouse",
                Category = "Electronics",
                Price = 25,
                QuantityInStock = 10
            };

            context.Products.AddRange(keyboard, mouse);

            context.StockTransactions.AddRange(
                new StockTransaction
                {
                    Product = keyboard,
                    TransactionType = "Incoming",
                    Quantity = 5
                },
                new StockTransaction
                {
                    Product = mouse,
                    TransactionType = "Incoming",
                    Quantity = 3
                });

            await context.SaveChangesAsync();

            var service = new StockTransactionService(context);

            var result = await service.GetPagedAsync("Keyboard", null, 1);

            Assert.Single(result.Transactions);
            Assert.Equal("Keyboard", result.Transactions[0].Product.Name);
        }

        [Fact]
        public async Task GetPagedAsync_FiltersByTransactionType()
        {
            using var context = CreateContext();

            var product = new Product
            {
                Name = "Headphones",
                Category = "Electronics",
                Price = 80,
                QuantityInStock = 10
            };

            context.Products.Add(product);

            context.StockTransactions.AddRange(
                new StockTransaction
                {
                    Product = product,
                    TransactionType = "Incoming",
                    Quantity = 5
                },
                new StockTransaction
                {
                    Product = product,
                    TransactionType = "Outgoing",
                    Quantity = 2
                });

            await context.SaveChangesAsync();

            var service = new StockTransactionService(context);

            var result = await service.GetPagedAsync(null, "Outgoing", 1);

            Assert.Single(result.Transactions);
            Assert.Equal("Outgoing", result.Transactions[0].TransactionType);
        }
    }
}
