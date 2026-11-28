using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;

namespace StockFlow.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;

        public SupplierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .Include(s => s.Deliveries)
                .OrderBy(s => s.CompanyName)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .Include(s => s.Deliveries)
                .FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task CreateAsync(Supplier supplier)
        {
            var newSupplier = new Supplier
            {
                CompanyName = supplier.CompanyName,
                ContactPerson = supplier.ContactPerson,
                Email = supplier.Email,
                PhoneNumber = supplier.PhoneNumber,
                Address = supplier.Address
            };

            _context.Suppliers.Add(newSupplier);
            await _context.SaveChangesAsync();
        }


        public async Task<bool> UpdateAsync(int id, Supplier supplier)
        {
            var existingSupplier = await _context.Suppliers.FindAsync(id);

            if (existingSupplier == null)
                return false;

            existingSupplier.CompanyName = supplier.CompanyName;
            existingSupplier.ContactPerson = supplier.ContactPerson;
            existingSupplier.Email = supplier.Email;
            existingSupplier.PhoneNumber = supplier.PhoneNumber;
            existingSupplier.Address = supplier.Address;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.Deliveries)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null || supplier.Deliveries.Any())
                return false;

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
