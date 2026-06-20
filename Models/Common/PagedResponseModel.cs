namespace StockNews.Web.Models.Common
{
    public class PagedResponseModel<T>
    {
        public List<T> Items{get;set;} = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}
