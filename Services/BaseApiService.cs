using StockNews.Web.Constants;
using StockNews.Web.Interfaces;
using System.Net.Http.Headers;

namespace StockNews.Web.Services;

public class BaseApiService
    : IBaseApiService
{
    protected readonly HttpClient _httpClient;

    protected readonly IConfiguration _configuration;

    protected readonly IHttpContextAccessor _httpContextAccessor;

    public BaseApiService(HttpClient httpClient,IConfiguration configuration,IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;

        _configuration = configuration;

        _httpContextAccessor = httpContextAccessor;

        _httpClient.BaseAddress =
            new Uri(
                _configuration[
                    "ApiSettings:BaseUrl"]!);

        var token =
            _httpContextAccessor.HttpContext?
                .Session
                .GetString(
                    SessionConstants.AccessToken);

        if (!string.IsNullOrEmpty(token))
        {
            AddBearerToken(token);
        }
    }

    public void AddBearerToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",token);
    }
}