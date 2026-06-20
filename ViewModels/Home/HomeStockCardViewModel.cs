namespace StockNews.Web.ViewModels.Home
{
    public class HomeStockCardViewModel
    {
        public int StockId { get; set; }

        public string Symbol { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public decimal NSEPrice { get; set; }

        public decimal BSEPrice { get; set; }
    }
}
