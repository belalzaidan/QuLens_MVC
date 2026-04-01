using Qulens.Models;
using Qulens.Services; // Add this line
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Qulens.DAL.Comments;

public class CommentRepository : ICommentRepository
{
    private readonly QulensDb _db;
    private readonly ILogger<CommentRepository> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthService _authService;
    public CommentRepository(QulensDb db, ILogger<CommentRepository> logger, IHttpContextAccessor httpContextAccessor, AuthService authService)
    {
        _db = db;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _authService = authService;
    }
    
    // Implement the ICommentRepository interface
    public async Task<IEnumerable<Comment>?> GetAll()
    {
        try
        {
            // Return all comments from the database
            return await _db.Comments.ToListAsync();
        }
        catch (Exception e)
        {
            // Log the error message and return null
            _logger.LogError("[CommentRepository] Comment ToListAsync() failed when GetAll(), error message: {e}", e.Message);
            return null;
        }
    }
    // return a comment by its Comment ID
    public async Task<Comment?> GetByID(int id)
    {
        try
        {
            // Find the comment by its ID
            return await _db.Comments.FindAsync(id);
        }
        catch (Exception e)
        {
            // Log the error message and return null
            _logger.LogError("[CommentRepository] Comment FindAsync() failed when GetByID(), error message: {e}", e.Message);
            return null;
        }
    }
    
    // Create a new comment   
    public async Task<bool> Create(Comment comment, int postId)
    {
        try
        {
            // Get the AuthToken from the request cookies
            var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
            if (token == null)
            {
                // Log the error message and return false in case the token is null
                _logger.LogInformation("Token is null when creating comment");
                _logger.LogError("[CommentRepository] AuthToken is null when creating comment");
                return false;
            }
            // Get the UserId from the token
            string UserId = _authService.GetUserIdFromToken(token);
            // Set the UserId and PostId for the comment
            comment.UserId = int.Parse(UserId);
            comment.PostId = postId;
            // Add the comment to the database with the UserId and PostId
            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            // Log the error message and return false in case of an exception
            _logger.LogError("[CommentRepository] Comment AddAsync() failed when Create(), error message: {e}", e.Message);
            return false;
        }
        
    }
    public async Task<List<Comment>?> GetCommentsByPostId(int postId)
    {
        try
        {
            // Return all comments by PostId from the database
            return await _db.Comments.Where(c => c.PostId == postId).ToListAsync();
        }
        catch (Exception e)
        {
            // Log the error message and return null in case of an exception
            _logger.LogError("[CommentRepository] Comment ToListAsync() failed when GetCommentsByPostId(), error message: {e}", e.Message);
            return null;
        }
    }
}