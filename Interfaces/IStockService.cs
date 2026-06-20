using StockNews.Web.Models.Stock;
using StockNews.Web.Models.UserStock;

namespace StockNews.Web.Interfaces
{
    public interface IStockService
    {
        Task<List<StockItemModel>>GetStocksAsync();

        Task<StockPriceModel?>GetStockPriceAsync(string companyName);

        Task<StockNewsApiResponseModel?>GetStockNewsAsync(string symbol,string companyName);


        Task<bool>AddStockAsync(int stockId);

        Task<List<UserStockModel>>GetUserStocksAsync();

        Task<bool>RemoveUserStockAsync(int userStockId);

        Task<List<StockItemModel>>SearchStocksAsync(string term);


    }
}