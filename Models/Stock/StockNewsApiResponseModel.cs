namespace StockNews.Web.Models.Stock
{
    public class StockNewsApiResponseModel
    {
        public StockPriceModel? StockPrice{get;set;}

        public List<NewsItemModel> News{ get;set;} = new();
    }
}
