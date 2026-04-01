using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Qulens.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Qulens.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var token = Request.Cookies["AuthToken"];
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login", "User");
        }
        return View();
    }

    private bool ValidateToken(string token)
        {
            // Implement your JWT token validation logic here
            // This is a placeholder implementation
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            // Add your JWT validation logic here
            // For example, you can use JwtSecurityTokenHandler to validate the token

            return true;
        }

        // Override OnActionExecuting to check for JWT token
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var token = Request.Cookies["AuthToken"];
            if (token == null || !ValidateToken(token))
            {
                // Redirect to login page if token is invalid
                context.Result = RedirectToAction("Login", "User");
            }
        }
    public bool IsAuthenticated()
    {
        var token = Request.Cookies["AuthToken"];
        return !string.IsNullOrEmpty(token);
    }
}
