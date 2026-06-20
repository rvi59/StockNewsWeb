using StockNews.Web.Models.Admin;

namespace StockNews.Web.Interfaces
{
    public interface IAdminService
    {
        Task<List<UserListViewModel>>GetUsersAsync();

        Task<bool> ToggleUserStatusAsync(int userId);

        Task<bool> CreateStockAsync(CreateStockViewModel model);

        Task<BulkUploadResultViewModel?>BulkUploadStocksAsync(IFormFile file);

        Task<List<StockListViewModel>>GetStocksAsync();

        Task<bool>DeleteStockAsync(int stockId);

        Task<DashboardSummaryViewModel>GetDashboardSummaryAsync();

        Task<EditStockViewModel>GetStockByIdAsync(int stockId);

        Task<bool>UpdateStockAsync(EditStockViewModel model);

    }
}
