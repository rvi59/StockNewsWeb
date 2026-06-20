using Newtonsoft.Json;
using StockNews.Web.Interfaces;
using StockNews.Web.Models.Common;
using StockNews.Web.Models.Stock;
using StockNews.Web.Models.UserStock;

namespace StockNews.Web.Services
{
    public class StockService : BaseApiService,IStockService
    {
        public StockService(HttpClient httpClient,IConfiguration configuration,IHttpContextAccessor httpContextAccessor): base(httpClient,configuration,httpContextAccessor)
        {
        }

        public async Task<List<StockItemModel>>GetStocksAsync()
        {
            var response = await _httpClient.GetAsync("api/stock/search?pageNumber=1&pageSize=20");

            var content = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<ApiResponseModel<PagedResponseModel<StockItemModel>>>(content);

            return apiResponse?.Data?.Items ?? new List<StockItemModel>();
        }

        public async Task<StockPriceModel?>GetStockPriceAsync(string companyName)
        {
            var response = await _httpClient.GetAsync($"api/stocknews/{companyName}");

            var content = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<ApiResponseModel<StockNewsApiResponseModel>>(content);

            return apiResponse?.Data?.StockPrice;
        }


        public async Task<StockNewsApiResponseModel?>GetStockNewsAsync( string symbol,string companyName)
        {
            var response =await _httpClient.GetAsync($"api/stocknews?" +$"symbol={symbol}" + $"&companyName={Uri.EscapeDataString(companyName)}");

            var content =await response.Content.ReadAsStringAsync();

            var apiResponse =JsonConvert.DeserializeObject<ApiResponseModel<StockNewsApiResponseModel>>(content);

            return apiResponse?.Data;
        }




        public async Task<bool>AddStockAsync(int stockId)
        {
            var request = new AddUserStockRequestModel{StockId = stockId};

            var response = await _httpClient.PostAsJsonAsync("api/UserStock",request);

            return response.IsSuccessStatusCode;
        }


        public async Task<List<UserStockModel>>GetUserStocksAsync()
        {
            var response = await _httpClient.GetAsync("api/UserStock");
            
            var content =await response.Content.ReadAsStringAsync();

            var apiResponse =JsonConvert.DeserializeObject<ApiResponseModel<List<UserStockModel>>>(content);

            return apiResponse?.Data?? new List<UserStockModel>();
        }


        public async Task<bool>RemoveUserStockAsync(int userStockId)
        {
            var response =await _httpClient.DeleteAsync($"api/UserStock/{userStockId}");

            return response.IsSuccessStatusCode;
        }


        public async Task<List<StockItemModel>>SearchStocksAsync(string term)
        {
            var response =
                await _httpClient.GetAsync(
                    $"api/stock/search?" +
                    $"searchTerm={Uri.EscapeDataString(term)}" +
                    $"&pageNumber=1&pageSize=10");

            var content =
                await response.Content
                    .ReadAsStringAsync();

            var apiResponse =
                JsonConvert.DeserializeObject<
                    ApiResponseModel<
                        PagedResponseModel<StockItemModel>>>(
                            content);

            return apiResponse?.Data?.Items
                   ?? new List<StockItemModel>();
        }



    }
}
