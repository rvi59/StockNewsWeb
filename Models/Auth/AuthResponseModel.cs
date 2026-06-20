namespace StockNews.Web.Models.Auth
{
    public class AuthResponseModel
    {
        public string AccessToken { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<string> Roles {get;set;} = new();
    }
}
