using Qulens.Models;
using Qulens.DAL;
using Qulens.DAL.Comments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Qulens.Controllers;

public class CommentController :Controller
{
    private readonly ICommentRepository _icommentRepository;
    private readonly ILogger<CommentController> _logger;    
    public CommentController(ICommentRepository icommentRepository, ILogger<CommentController> logger)
    {
        _icommentRepository = icommentRepository;
        _logger = logger;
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
        var comments = await _icommentRepository.GetAll();
        if (comments == null)
        {
            _logger.LogError("[CommnetController] Comments list is null while exeuting GetAll method.");
            return NotFound("Comment list is null.");
        }
        return View(comments);
    }
    [HttpGet] 
    public IActionResult Create(int postId)
    {
        ViewData["PostId"] = postId;
        
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Createcomment(Comment comment)
    {
        if (ModelState.IsValid)
        {
            var postid= comment.PostId;
            _logger.LogWarning("postContent: " + comment.Content);
            bool returnedOk = await _icommentRepository.Create(comment, postid);
            if (returnedOk)
            {
                return RedirectToAction("Index", "Post");
            }
        }
        TempData["ErrorMessage"] = "Invalid comment no content";
        
        return RedirectToAction("Create", new { postId = comment.PostId });
    }
}
