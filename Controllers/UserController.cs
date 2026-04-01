using System;
using Microsoft.AspNetCore.Mvc;
using Qulens.Models;
using Qulens.DAL;
using Qulens.Services;
using Qulens.DAL.Profiles;
using Qulens.DAL.Users;
namespace Qulens.Controllers;

public class UserController : Controller
{
    private readonly AuthService _authService;

    private readonly IUserRepository _userRepository;
    private readonly IProfileRepository _profileRepository;
    public UserController(IUserRepository userRepository, IProfileRepository profileRepository, AuthService authService)
    {
        _userRepository = userRepository;
        _profileRepository = profileRepository;
        _authService = authService;
    }
    
    public async Task<IActionResult> Index()
    {
        var users = await _userRepository.GetAll();
        return View(users);
    }
    public IActionResult Login()
    {
        return View();
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(User user)
    {
        user.HashPassword();
        await _userRepository.Create(user);

        var profileCreated = await _profileRepository.CreateProfile(user);
        if (!profileCreated)
        {
            // Handle the failure (e.g., log the error and return the Create view)
            // TODO: Add ViewData or ViewBag for error messaging if needed
            return View("Create", user);  // Return the same view to indicate failure
        }

        var token = _authService.GenerateJwtToken(user);
        Response.Cookies.Append("AuthToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        return RedirectToAction("Index", "Post");
    }
}