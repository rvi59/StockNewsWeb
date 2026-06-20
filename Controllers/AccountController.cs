using Microsoft.AspNetCore.Mvc;
using StockNews.Web.Constants;
using StockNews.Web.Interfaces;
using StockNews.Web.Models.Auth;
using StockNews.Web.Models.Common;

namespace StockNews.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestModel model)
        {
            var response =await _authService.LoginAsync(model);

            if (response == null || !response.Success)
            {
                ViewBag.Error =
                    response?.Errors?.FirstOrDefault()
                    ?? "Login failed.";

                return View(model);
            }

            HttpContext.Session.SetString(
                SessionConstants.AccessToken,
                response.Data!.AccessToken);

            HttpContext.Session.SetString(
                SessionConstants.RefreshToken,
                response.Data.RefreshToken);

            HttpContext.Session.SetString(
                SessionConstants.UserName,
                response.Data.FullName);

            HttpContext.Session.SetString(
                SessionConstants.UserRole,
                response.Data.Roles.FirstOrDefault()
                ?? "");

            return RedirectToAction("Index","Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequestModel model)
        {
            var response = await _authService.RegisterAsync(model);

            if (response == null || !response.Success)
            {
                ViewBag.Error =
                    response?.Errors?.FirstOrDefault()
                    ?? "Registration failed.";

                return View(model);
            }

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
