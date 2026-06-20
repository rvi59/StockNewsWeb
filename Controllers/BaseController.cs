using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StockNews.Web.Constants;

namespace StockNews.Web.Controllers;

public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var token = HttpContext.Session.GetString(SessionConstants.AccessToken);

        var controller = context.RouteData.Values["controller"]?.ToString();

        if (string.IsNullOrEmpty(token) && controller != "Account")
        {
            context.Result =RedirectToAction("Login","Account");
        }

        base.OnActionExecuting(context);
    }
}