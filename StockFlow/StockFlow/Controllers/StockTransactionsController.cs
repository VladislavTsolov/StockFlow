using Microsoft.AspNetCore.Mvc;
using StockFlow.Services;
using Microsoft.AspNetCore.Authorization;

namespace StockFlow.Controllers
{
    [Authorize]
    public class StockTransactionsController : Controller
    {
        private readonly IStockTransactionService _stockTransactionService;

        public StockTransactionsController(
            IStockTransactionService stockTransactionService)
        {
            _stockTransactionService = stockTransactionService;
        }

        public async Task<IActionResult> Index(
            string? searchString,
            string? transactionType,
            int page = 1)
        {
            var result = await _stockTransactionService.GetPagedAsync(
                searchString, transactionType, page);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.SearchString = searchString;
            ViewBag.TransactionType = transactionType;

            return View(result.Transactions);
        }
    }
}
