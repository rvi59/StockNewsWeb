using Newtonsoft.Json;
using StockNews.Web.Interfaces;
using StockNews.Web.Models.Admin;
using StockNews.Web.Models.Common;

namespace StockNews.Web.Services
{
    public class AdminService
    : BaseApiService,
      IAdminService
    {
        public AdminService(HttpClient httpClient,IConfiguration configuration,IHttpContextAccessor httpContextAccessor)
            : base(
                httpClient,
                configuration,
                httpContextAccessor)
        {
        }

        public async Task<List<UserListViewModel>>GetUsersAsync()
        {
            var response = await _httpClient.GetAsync("api/admin/users");

            var content = await response.Content.ReadAsStringAsync();

            var apiResponse =
                JsonConvert.DeserializeObject<
                    ApiResponseModel<
                        List<UserListViewModel>>>(
                            content);

            return apiResponse?.Data ?? new List<UserListViewModel>();
        }

        public async Task<bool>ToggleUserStatusAsync(int userId)
        {
            var response =
                await _httpClient.PutAsync(
                    $"api/admin/toggle-user-status/{userId}",
                    null);

            return response.IsSuccessStatusCode;
        }


        public async Task<bool>CreateStockAsync(CreateStockViewModel model)
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/admin/create-stock",
                    model);

            return response.IsSuccessStatusCode;
        }


        public async Task<BulkUploadResultViewModel?>BulkUploadStocksAsync(IFormFile file)
        {
            using var content = new MultipartFormDataContent();

            using var stream = file.OpenReadStream();

            var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new System.Net.Http.Headers
                    .MediaTypeHeaderValue(
                        file.ContentType);

            content.Add(
                fileContent,
                "file",
                file.FileName);

            var response =
                await _httpClient.PostAsync(
                    "api/admin/bulk-upload-stocks",
                    content);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var json  = await response.Content.ReadAsStringAsync();

            var apiResponse =
                JsonConvert.DeserializeObject<
                    ApiResponseModel<
                        BulkUploadResultViewModel>>(
                            json);

            return apiResponse?.Data;
        }


        public async Task<List<StockListViewModel>>GetStocksAsync()
        {
            var response = await _httpClient.GetAsync("api/admin/stocks");

            var content = await response.Content.ReadAsStringAsync();

            var apiResponse =
                JsonConvert.DeserializeObject<
                    ApiResponseModel<
                        List<StockListViewModel>>>(
                            content);

            return apiResponse?.Data?? new List<StockListViewModel>();
        }


        public async Task<bool>DeleteStockAsync(int stockId)
        {
            var response = await _httpClient.DeleteAsync($"api/admin/stock/{stockId}");

            return response.IsSuccessStatusCode;
        }


        public async Task<DashboardSummaryViewModel>GetDashboardSummaryAsync()
        {
            var response = await _httpClient.GetAsync("api/admin/dashboard-summary");

            var content =await response.Content.ReadAsStringAsync();

            var apiResponse =
                JsonConvert.DeserializeObject<
                    ApiResponseModel<
                        DashboardSummaryViewModel>>(
                            content);

            return apiResponse?.Data ?? new DashboardSummaryViewModel();
        }


        public async Task<EditStockViewModel>GetStockByIdAsync(int stockId)
        {
            var response =await _httpClient.GetAsync($"api/admin/stock/{stockId}");

            var content = await response.Content.ReadAsStringAsync();

            var apiResponse =
                JsonConvert.DeserializeObject<
                    ApiResponseModel<
                        EditStockViewModel>>(content);

            return apiResponse!.Data;
        }


        public async Task<bool>UpdateStockAsync(EditStockViewModel model)
        {
            var response = await _httpClient.PutAsJsonAsync("api/admin/stock",model);

            return response.IsSuccessStatusCode;
        }


    }
}
