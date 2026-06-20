namespace StockNews.Web.Models.Stock
{
    public class StockPriceModel
    {
        public string CompanyName { get; set; } = string.Empty;

        public decimal NSEPrice { get; set; }

        public decimal BSEPrice { get; set; }
    }
}
