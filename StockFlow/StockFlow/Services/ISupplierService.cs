using StockFlow.Models;

namespace StockFlow.Services
{
    public interface ISupplierService
    {
        Task<List<Supplier>> GetAllAsync();
        Task<Supplier?> GetByIdAsync(int id);
        Task CreateAsync(Supplier supplier);
        Task<bool> UpdateAsync(int id, Supplier supplier);
        Task<bool> DeleteAsync(int id);
    }
}
