namespace StockNews.Web.Models.UserStock
{
    public class UserStockModel
    {
        public int UserStockId { get; set; }

        public int StockId { get; set; }

        public string Symbol { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;
    }
}