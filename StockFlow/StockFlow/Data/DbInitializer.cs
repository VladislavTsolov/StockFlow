
using Microsoft.EntityFrameworkCore;
using StockFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace StockFlow.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!await context.Suppliers.AnyAsync())
            {
                var suppliers = new List<Supplier>
                {
                    new Supplier
                    {
                        CompanyName = "TechSource Ltd.",
                        ContactPerson = "Ivan Petrov",
                        Email = "contact@techsource.example",
                        PhoneNumber = "+359 888 111 222",
                        Address = "Sofia, Bulgaria"
                    },
                    new Supplier
                    {
                        CompanyName = "Global Electronics",
                        ContactPerson = "Maria Ivanova",
                        Email = "sales@globalelectronics.example",
                        PhoneNumber = "+359 888 333 444",
                        Address = "Plovdiv, Bulgaria"
                    },
                    new Supplier
                    {
                        CompanyName = "Office Supplies BG",
                        ContactPerson = "Georgi Dimitrov",
                        Email = "office@supplies.example",
                        PhoneNumber = "+359 888 555 666",
                        Address = "Varna, Bulgaria"
                    }
                };

                await context.Suppliers.AddRangeAsync(suppliers);
            }

            if (!await context.Products.AnyAsync())
            {
                var products = new List<Product>
                {
                    new Product
                    {
                        Name = "Wireless Mouse",
                        Category = "Peripherals",
                        Price = 29.99m,
                        QuantityInStock = 50
                    },
                    new Product
                    {
                        Name = "Mechanical Keyboard",
                        Category = "Peripherals",
                        Price = 89.99m,
                        QuantityInStock = 25
                    },
                    new Product
                    {
                        Name = "27-inch Monitor",
                        Category = "Monitors",
                        Price = 249.99m,
                        QuantityInStock = 15
                    },
                    new Product
                    {
                        Name = "USB-C Hub",
                        Category = "Accessories",
                        Price = 39.99m,
                        QuantityInStock = 40
                    },
                    new Product
                    {
                        Name = "External SSD 1TB",
                        Category = "Storage",
                        Price = 119.99m,
                        QuantityInStock = 20
                    }
                };

                await context.Products.AddRangeAsync(products);
            }

            await context.SaveChangesAsync();
        }
    }
}
