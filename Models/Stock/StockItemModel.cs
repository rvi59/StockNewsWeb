namespace StockNews.Web.Models.Stock
{
    public class StockItemModel
    {
        public int Id { get; set; }

        public string Symbol { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;
    }
}
