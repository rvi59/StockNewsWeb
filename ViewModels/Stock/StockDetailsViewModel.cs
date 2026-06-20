using StockNews.Web.Models.Stock;

namespace StockNews.Web.ViewModels.Stock
{
    public class StockDetailsViewModel
    {
        public string CompanyName { get; set; } = string.Empty;

        public decimal NSEPrice { get; set; }

        public decimal BSEPrice { get; set; }

        public List<NewsItemModel> News{get;set;} = new();
    }
}
