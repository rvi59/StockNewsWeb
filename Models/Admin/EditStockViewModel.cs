namespace StockNews.Web.Models.Admin
{
    public class EditStockViewModel
    {
        public int Id { get; set; }

        public string Symbol { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string Series { get; set; } = string.Empty;

        public string ISINNumber { get; set; } = string.Empty;

        public decimal FaceValue { get; set; }

        public decimal PaidUpValue { get; set; }

        public int MarketLot { get; set; }

        public DateTime? DateOfListing { get; set; }


    }
}
