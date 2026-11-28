using StockFlow.Models;

namespace StockFlow.Services
{
    public interface IStockTransactionService
    {
        Task<(List<StockTransaction> Transactions, int TotalPages, int CurrentPage)>
            GetPagedAsync(string? searchString, string? transactionType, int page);
    }
}
