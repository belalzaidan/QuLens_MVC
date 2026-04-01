using Microsoft.AspNetCore.Mvc;
using Qulens.Services;
using Qulens.Models;
using Qulens.DAL.Users;
using System.Threading.Tasks;
using Qulens.DAL;

namespace Qulens.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AuthService _authService;
        private readonly IUserRepository _userRepository;

        public AuthController(AuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginModel login)
        {
            var user = await _userRepository.GetByUsername(login.UserName);
            if (user == null || !user.VerifyPassword(login.Password))
            {
                TempData["ErrorMessage"] = "Invalid username or password";
                return RedirectToAction("Login", "User");
            }

            var token = _authService.GenerateJwtToken(user);
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });
            // Store the token in a cookie or session if needed

            // Redirect to Home/Index
            return RedirectToAction("Index", "Post");
        }

        public IActionResult Logout()
        {
            _authService.Logout(HttpContext);
            return RedirectToAction("Login", "User");
        }
    }
}