namespace StockNews.Web.Models.Stock
{
    public class NewsItemModel
    {
        public string Title { get; set; } = string.Empty;

        public string Link { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;

        public DateTime PublishedAt { get; set; }
    }
}
