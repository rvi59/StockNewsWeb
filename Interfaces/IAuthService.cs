using StockNews.Web.Models.Auth;
using StockNews.Web.Models.Common;

namespace StockNews.Web.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponseModel<AuthResponseModel>?> LoginAsync(LoginRequestModel request);

        Task<ApiResponseModel<AuthResponseModel>?> RegisterAsync(RegisterRequestModel request);
    }
}
