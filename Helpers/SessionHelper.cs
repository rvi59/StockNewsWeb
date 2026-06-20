using StockNews.Web.Constants;

namespace StockNews.Web.Helpers
{
    public static class SessionHelper
    {
        public static string? GetAccessToken(IHttpContextAccessor accessor)
        {
            return accessor.HttpContext?.Session.GetString(SessionConstants.AccessToken);
        }

        public static string? GetUserName(IHttpContextAccessor accessor)
        {
            return accessor.HttpContext?.Session.GetString(SessionConstants.UserName);
        }

        public static string? GetUserRole(IHttpContextAccessor accessor)
        {
            return accessor.HttpContext?.Session.GetString(SessionConstants.UserRole);
        }
    }
}
