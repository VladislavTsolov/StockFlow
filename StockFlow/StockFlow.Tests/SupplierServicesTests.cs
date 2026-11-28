using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Services;

namespace StockFlow.Tests
{
    public class SupplierServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_AddsSupplierToDatabase()
        {
            using var context = CreateContext();
            var service = new SupplierService(context);

            var supplier = new Supplier
            {
                CompanyName = "Test Supplier",
                Email = "test@example.com"
            };

            await service.CreateAsync(supplier);

            var result = await context.Suppliers.FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.Equal("Test Supplier", result.CompanyName);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsSuppliersOrderedByCompanyName()
        {
            using var context = CreateContext();
            context.Suppliers.AddRange(
                new Supplier { CompanyName = "Zeta Supplies" },
                new Supplier { CompanyName = "Alpha Supplies" });

            await context.SaveChangesAsync();

            var service = new SupplierService(context);

            var result = await service.GetAllAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("Alpha Supplies", result[0].CompanyName);
            Assert.Equal("Zeta Supplies", result[1].CompanyName);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsCorrectSupplier()
        {
            using var context = CreateContext();

            var supplier = new Supplier { CompanyName = "Test Supplier" };
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();

            var service = new SupplierService(context);

            var result = await service.GetByIdAsync(supplier.Id);

            Assert.NotNull(result);
            Assert.Equal(supplier.Id, result.Id);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesSupplierDetails()
        {
            using var context = CreateContext();

            var supplier = new Supplier
            {
                CompanyName = "Old Name",
                Email = "old@example.com"
            };

            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();

            var service = new SupplierService(context);

            var updatedSupplier = new Supplier
            {
                CompanyName = "New Name",
                Email = "new@example.com",
                PhoneNumber = "123456789"
            };

            var result = await service.UpdateAsync(supplier.Id, updatedSupplier);

            var updated = await context.Suppliers.FindAsync(supplier.Id);

            Assert.True(result);
            Assert.NotNull(updated);
            Assert.Equal("New Name", updated.CompanyName);
            Assert.Equal("new@example.com", updated.Email);
            Assert.Equal("123456789", updated.PhoneNumber);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsFalseWhenSupplierDoesNotExist()
        {
            using var context = CreateContext();
            var service = new SupplierService(context);

            var supplier = new Supplier { CompanyName = "Missing Supplier" };

            var result = await service.UpdateAsync(999, supplier);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_RemovesSupplierWithoutDeliveries()
        {
            using var context = CreateContext();

            var supplier = new Supplier { CompanyName = "Test Supplier" };
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();

            var service = new SupplierService(context);

            var result = await service.DeleteAsync(supplier.Id);

            Assert.True(result);
            Assert.Null(await context.Suppliers.FindAsync(supplier.Id));
        }

        [Fact]
        public async Task DeleteAsync_PreventsDeletingSupplierWithDeliveries()
        {
            using var context = CreateContext();

            var supplier = new Supplier { CompanyName = "Test Supplier" };
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();

            context.Deliveries.Add(new Delivery
            {
                SupplierId = supplier.Id,
                DeliveryDate = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var service = new SupplierService(context);

            var result = await service.DeleteAsync(supplier.Id);

            Assert.False(result);
            Assert.NotNull(await context.Suppliers.FindAsync(supplier.Id));
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalseWhenSupplierDoesNotExist()
        {
            using var context = CreateContext();
            var service = new SupplierService(context);

            var result = await service.DeleteAsync(999);

            Assert.False(result);
        }
    }
}
