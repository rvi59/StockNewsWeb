using Microsoft.AspNetCore.Mvc;
using StockNews.Web.Interfaces;
using StockNews.Web.Models.Admin;

namespace StockNews.Web.Controllers
{
    public class AdminController: BaseController
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult>Users()
        {
            var users = await _adminService.GetUsersAsync();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult>ToggleUserStatus(int userId)
        {
            var result = await _adminService.ToggleUserStatusAsync(userId);

            if (result)
            {
                TempData["Success"] = "User status updated successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to update user status.";
            }

            return RedirectToAction("Users");
        }



        public IActionResult CreateStock()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult>CreateStock(CreateStockViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _adminService.CreateStockAsync(model);

            if (result)
            {
                TempData["Success"] = "Stock created successfully.";

                return RedirectToAction("CreateStock");
            }

            TempData["Error"] ="Unable to create stock.";

            return View(model);
        }



        public IActionResult BulkUpload()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult>BulkUpload(IFormFile file)
        {
            if (file == null ||
                file.Length == 0)
            {
                TempData["Error"] = "Please select CSV file.";

                return View();
            }

            var result = await _adminService.BulkUploadStocksAsync(file);

            if (result == null)
            {
                TempData["Error"] ="Bulk upload failed.";

                return View();
            }

            return View(result);
        }

        public async Task<IActionResult>Stocks()
        {
            var stocks = await _adminService.GetStocksAsync();

            return View(stocks);
        }



        [HttpPost]
        public async Task<IActionResult>DeleteStock(int stockId)
        {
            var result = await _adminService.DeleteStockAsync(stockId);

            if (result)
            {
                TempData["Success"] ="Stock deleted successfully.";
            }
            else
            {
                TempData["Error"] ="Unable to delete stock.";
            }

            return RedirectToAction("Stocks");
        }


        public async Task<IActionResult>EditStock(int stockId)
        {
            var stock = await _adminService.GetStockByIdAsync(stockId);

            return View(stock);
        }




        [HttpPost]
        public async Task<IActionResult>EditStock(EditStockViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _adminService.UpdateStockAsync(model);

            if (result)
            {
                TempData["Success"] ="Stock updated successfully.";

                return RedirectToAction("Stocks");
            }

            return View(model);
        }


    }
}
