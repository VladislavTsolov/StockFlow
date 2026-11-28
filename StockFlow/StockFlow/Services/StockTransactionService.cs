using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;

namespace StockFlow.Services
{
    public class StockTransactionService : IStockTransactionService
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public StockTransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<StockTransaction> Transactions, int TotalPages, int CurrentPage)>
            GetPagedAsync(string? searchString, string? transactionType, int page)
        {
            var transactions = _context.StockTransactions
                .Include(t => t.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                transactions = transactions.Where(t =>
                    t.Product.Name.Contains(searchString));
            }

            if (!string.IsNullOrWhiteSpace(transactionType))
            {
                transactions = transactions.Where(t =>
                    t.TransactionType == transactionType);
            }

            var totalRecords = await transactions.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);

            page = totalPages > 0
                ? Math.Clamp(page, 1, totalPages)
                : 1;

            var transactionList = await transactions
                .OrderByDescending(t => t.TransactionDate)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return (transactionList, totalPages, page);
        }
    }
}
