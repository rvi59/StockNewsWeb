using System.ComponentModel.DataAnnotations;

namespace StockNews.Web.Models.Admin
{
    public class CreateStockViewModel
    {
        [Required]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        public string Series { get; set; } = "EQ";
    }
}