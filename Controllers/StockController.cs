using Microsoft.AspNetCore.Mvc;
using StockNews.Web.Interfaces;
using StockNews.Web.ViewModels.Stock;

namespace StockNews.Web.Controllers;

public class StockController : BaseController
{
    private readonly IStockService _stockService;

    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }

    public async Task<IActionResult>Details(string symbol,string companyName)
    {
        var result = await _stockService.GetStockNewsAsync(symbol,companyName);

        if (result == null)
        {
            return View(new StockDetailsViewModel());
        }

        var model =
            new StockDetailsViewModel
            {
                CompanyName = companyName,

                NSEPrice = result.StockPrice?.NSEPrice ?? 0,

                BSEPrice = result.StockPrice?.BSEPrice ?? 0,

                News = result.News
            };

        return View(model);
    }


    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult>Add(int stockId)
    {
        var result = await _stockService.AddStockAsync(stockId);

        if (result)
        {
            TempData["Success"] = "Stock added successfully.";
        }
        else
        {
            TempData["Error"] = "Unable to add stock.";
        }

        return RedirectToAction("Add");
    }


    [HttpGet]
    public async Task<IActionResult>Search(string term)
    {
        var result = await _stockService.SearchStocksAsync(term);

        return Json(result);
    }



    [HttpGet]
    public async Task<IActionResult>MyStocks()
    {
        var stocks = await _stockService.GetUserStocksAsync();

        return View(stocks);
    }



    [HttpPost]
    public async Task<IActionResult>Remove(int userStockId)
    {
        var result = await _stockService.RemoveUserStockAsync(userStockId);

        if (result)
        {
            TempData["Success"] = "Stock removed successfully.";
        }
        else
        {
            TempData["Error"] = "Unable to remove stock.";
        }

        return RedirectToAction("MyStocks");
    }







}