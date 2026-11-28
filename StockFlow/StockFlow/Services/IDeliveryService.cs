using StockFlow.Models.ViewModels;
namespace StockFlow.Services
{
    public interface IDeliveryService
    {
        Task CreateAsync(CreateDeliveryViewModel viewModel);
    }
}
