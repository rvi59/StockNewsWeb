using Newtonsoft.Json;
using StockNews.Web.Constants;
using StockNews.Web.Interfaces;
using StockNews.Web.Models.Auth;
using StockNews.Web.Models.Common;
using System.Text;

namespace StockNews.Web.Services
{
    public class AuthService
    : BaseApiService,
      IAuthService
    {
        public AuthService(HttpClient httpClient,IConfiguration configuration,IHttpContextAccessor httpContextAccessor)
    : base(
        httpClient,
        configuration,
        httpContextAccessor)
        { }

        public async Task<ApiResponseModel<AuthResponseModel>?>LoginAsync(LoginRequestModel request)
        {
            var json = JsonConvert.SerializeObject(request);

            var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PostAsync(
                    ApiRoutes.Login,
                    content);

            var responseContent =
                await response.Content
                    .ReadAsStringAsync();

            return JsonConvert.DeserializeObject<
                ApiResponseModel<AuthResponseModel>>(
                    responseContent);
        }

        public async Task<ApiResponseModel<AuthResponseModel>?>RegisterAsync(RegisterRequestModel request)
        {
            var json =
                JsonConvert.SerializeObject(request);

            var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PostAsync(
                    ApiRoutes.Register,
                    content);

            var responseContent = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<
                ApiResponseModel<AuthResponseModel>>(
                    responseContent);
        }
    }
}
