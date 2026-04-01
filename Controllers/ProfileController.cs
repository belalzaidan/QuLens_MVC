using System;
using Microsoft.AspNetCore.Mvc;
using Qulens.Models;
using Qulens.DAL;
using Qulens.DAL.Profiles;
using Qulens.ViewModels;
using Qulens.Services;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc.Filters;
using Qulens.DAL.Posts;

namespace Qulens.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IProfileRepository _profileRepository;
        private readonly ILogger<ProfileController> _logger;
        private readonly AuthService _authService;
        private readonly IWebHostEnvironment _environment;
        private readonly IPostRepository _postRepository;

        public ProfileController(IProfileRepository profileRepository, ILogger<ProfileController> logger, AuthService authService, IWebHostEnvironment environment, IPostRepository postRepository)
        {
            _profileRepository = profileRepository;
            _logger = logger;
            _authService = authService; 
            _environment = environment;
            _postRepository = postRepository;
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
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var token = Request.Cookies["AuthToken"];
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "User");
            }
            var userId = _authService.GetUserIdFromToken(token);
            var userIdInt = int.Parse(userId);
            _logger.LogWarning("ProfileId from that is comming from _Layout controller: " + userIdInt);
            var profile = await _profileRepository.GetByUserId(userIdInt);
            _logger.LogWarning("ProfileId from that is comming from _Layout controller: " + profile);
            if (profile == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var profileViewModel = new ProfileViewModel(profile,isOwner: true);
            var posts = await _postRepository.GetPostsByUserId(profile.UserId);
            profileViewModel.Posts = posts;

            return View(profileViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var token = Request.Cookies["AuthToken"];
            var profile = await _profileRepository.GetById(id);
            var loggedInProfile = await _profileRepository.GetProfile();
            _logger.LogInformation("ProfileId from controller: " + loggedInProfile?.ProfileId);
            var isOwner = loggedInProfile?.ProfileId == id;
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "User");
            }
            if (profile == null)
            {
                _logger.LogWarning("Profile not found for id: " + id);
                return NotFound();
            }
            var posts = await _postRepository.GetPostsByUserId(profile.UserId);
            var profileViewModel = new ProfileViewModel(profile, isOwner);
            profileViewModel.Posts = posts;
            return View(profileViewModel);
        }
        
        [HttpGet]
        public async Task<IActionResult> Search(string profileName)
        {
            if (string.IsNullOrEmpty(profileName))
            {
                return View(new List<Profile>());
            }

            var profiles = await _profileRepository.SearchProfilesByNameAsync(profileName);
            return View(profiles);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateProfile(int id )
        {
            var profile = await _profileRepository.GetById(id);
            
            if (profile == null)
            {
                return NotFound();
            }
            return View(profile);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(Profile profile)       
        {
            
            if (ModelState.IsValid)
            {
                bool returnedOk = await _profileRepository.UpdateProfile(profile);
                if (returnedOk)
                {
                    _logger.LogWarning("ProfileId from controller: " + profile.ProfileId);
                    return RedirectToAction("Details", new { id = profile.ProfileId });
                }
            }
            return View(profile);
        } 
        private async Task<string?> UploadImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("File", "Please select an image file.");
                return null;
            }

            // Ensure the uploads directory exists
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate a unique file name
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save the file to the uploads folder
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            // Return the relative path to the uploaded file
            return "/uploads/" + uniqueFileName;
        }
        
       
        public async Task<IActionResult> UploadProfilePhoto(int id, IFormFile imageFile)
        {
            
            var profile = await _profileRepository.GetById(id);
            
            if (profile == null)
            {
                return NotFound();
            }
            // Upload the image and set the image URL in the post model
                string? imageUrl = null;
                if (imageFile != null)
                {
                    imageUrl = await UploadImage(imageFile);
                }
                if (imageUrl != null)
                {
                    profile.ImageUrl = imageUrl;
                }
            
                if (imageUrl != null)
                {
                    profile.ImageUrl = imageUrl;
                    bool returnedOk = await _profileRepository.UpdateProfile(profile);
                    if (returnedOk)
                    {
                        
                        return RedirectToAction("Details", new { id = profile.ProfileId });
                    }
                }
                return View(profile);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            
            var profile = await _profileRepository.GetById(id);
            if (profile == null)
            {
                return NotFound();
            }
            return View("Delete", profile);
        } 
        [HttpPost]
        public async Task<IActionResult> DeleteProfileConfirmed(Profile profile)
        {
            _logger.LogWarning("ProfileId for deleting  from controller: " + profile.ProfileId);
            bool returnedOk = await _profileRepository.DeleteProfile(profile.ProfileId);
            if (returnedOk)
            {
                return RedirectToAction("Login", "User");
            }
            else
            {
                return View("Delete", profile);
            }
        }
       
    }
}
