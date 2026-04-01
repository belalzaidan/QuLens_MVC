
using Microsoft.AspNetCore.Mvc;
using Qulens.Models;
using Qulens.ViewModels;
using Qulens.DAL;
using Qulens.DAL.Posts;
using Qulens.DAL.Comments;
using Qulens.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Qulens.Controllers
{
    public class PostController : Controller
    {
        private readonly IPostRepository _postRepository;
        private readonly ILogger<PostController> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly ICommentRepository _commentRepository;
        private readonly AuthService _authService;

        public PostController(IPostRepository postRepository, ILogger<PostController> logger, IWebHostEnvironment environment, ICommentRepository commentRepository, AuthService authService)
        {
            _postRepository = postRepository;
            _logger = logger;
            _environment = environment;
            _commentRepository = commentRepository;
            _authService = authService;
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
        public async Task<IActionResult> Index()
        {
            var token = Request.Cookies["AuthToken"];
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var posts = await _postRepository.GetAll();
                if (posts == null || !posts.Any())
                {
                    _logger.LogWarning("[PostController] No posts found.");
                    return View(new List<PostComment>());
                }

                var postComments = new List<PostComment>();
                foreach (var post in posts)
                {
                    var isOwner = post.User?.UserId.ToString() == _authService.GetUserIdFromToken(token);
                    post.Comments = await _commentRepository.GetCommentsByPostId(post.PostId);
                    var postComment = new PostComment(post, post.Comments ?? new List<Comment>(), isOwner);
                    postComments.Add(postComment);
                }

                return View(postComments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PostController] An error occurred while fetching posts.");
                return NotFound("Post list is null.");
            }
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Combined upload functionality within the Create action
        [HttpPost]
        public async Task<IActionResult> Create(Post post, IFormFile? imageFile)
        {
            if (post == null)
            {
                _logger.LogError("[PostController] Post object is null.");
                TempData["ErrorMessage"] = "Post object is null.";
                return View(post); // Return the view with the post model
            }

            if (ModelState.IsValid)
            {
                // Upload the image and set the image URL in the post model
                string? imageUrl = null;
                if (imageFile != null)
                {
                    imageUrl = await UploadImage(imageFile);
                }
                if (imageUrl != null)
                {
                    post.ImageUrl = imageUrl;
                }

                // Save the post
                bool returnedOk = await _postRepository.Create(post);
                if (returnedOk)
                {
                    return RedirectToAction("Index");
                }
            }

            _logger.LogWarning("[PostController] Post model is not valid while creating a post.");
            ViewData["ErrorMessage"] = "Post model is not valid.";
            return RedirectToAction("Index"); // Return the view with the post model
        }

        // Helper method to upload the image and return the URL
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
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var post = await _postRepository.GetById(id);
            if (post == null)
            {
                _logger.LogError("[PostController] Post is null while editing a postId {PostId:0000}", id);
                return BadRequest("Post is not found for this ID.");
            }
            return View(post);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Post post, IFormFile? imageFile)
        {
            _logger.LogWarning("imageFile from the view: " + imageFile);

            if (imageFile != null && imageFile.Length > 0)
            {
                // Upload the new image and get the URL
                string? imageUrl = await UploadImage(imageFile);

                if (!string.IsNullOrEmpty(imageUrl))
                {
                    post.ImageUrl = imageUrl; // Update the ImageUrl with the new uploaded image URL
                }
            }

            if (ModelState.IsValid)
            {
                bool returnedOk = await _postRepository.Update(post);

                if (returnedOk)
                {
                    return RedirectToAction("Index");
                }
            }

            _logger.LogWarning("[PostController] Post model is not valid while updating a post.");
            return View(post);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _postRepository.GetById(id);
            if (post == null)
            {
                _logger.LogError("[PostController] Post is null while deleting a postId {PostId:0000}", id);
                return BadRequest("Post is not found for this ID.");
            }
            return View(post);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool returnedOk = await _postRepository.Delete(id);
            if (!returnedOk)
            {
                _logger.LogError("[PostController] Post deletion failed for postId {PostId:0000}", id);
                return BadRequest("Post deletion failed.");
            }
            return RedirectToAction("Index");
        }
    }
}
