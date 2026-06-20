using Microsoft.AspNetCore.Mvc;
using StockNews.Web.Constants;
using StockNews.Web.Interfaces;
using StockNews.Web.ViewModels.Home;

namespace StockNews.Web.Controllers;

public class HomeController
    : BaseController
{
    private readonly IStockService _stockService;

    private readonly IAdminService _adminService;

    public HomeController(IStockService stockService,IAdminService adminService)
    {
        _stockService = stockService;

        _adminService = adminService;
    }


    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString(SessionConstants.UserRole);

        if (role == "Admin")
        {
            var dashboard = await _adminService.GetDashboardSummaryAsync();

            return View("AdminDashboard",dashboard);
        }

        var stocks = await _stockService.GetUserStocksAsync();

        var tasks = stocks.Select(async stock =>
            {
                var stockData =
                    await _stockService
                        .GetStockNewsAsync(
                            stock.Symbol,
                            stock.CompanyName);

                return new HomeStockCardViewModel
                {
                    StockId = stock.StockId,

                    Symbol = stock.Symbol,

                    CompanyName = stock.CompanyName,

                    NSEPrice =
                        stockData?.StockPrice?.NSEPrice ?? 0,

                    BSEPrice =
                        stockData?.StockPrice?.BSEPrice ?? 0
                };
            });

        var model = (await Task.WhenAll(tasks)).ToList();

        return View(model);
    }

}