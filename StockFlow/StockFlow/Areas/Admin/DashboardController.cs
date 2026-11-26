using Microsoft.AspNetCore.Mvc;

namespace StockFlow.Areas.Admin
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
