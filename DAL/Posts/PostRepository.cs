using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Qulens.DAL.Comments;
using Qulens.Models;
using Qulens.Services;
using Serilog.Core;

namespace Qulens.DAL.Posts;

public class PostRepository : IPostRepository
{
    private readonly QulensDb _db;
    private readonly ILogger<PostRepository> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthService _authService;
    private readonly ICommentRepository _commentRepository;

    public PostRepository(QulensDb db, ILogger<PostRepository> logger, IHttpContextAccessor httpContextAccessor, AuthService authService, ICommentRepository commentRepository)
    {
        _db = db;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _authService = authService;
        _commentRepository = commentRepository;
    }

    public async Task<IEnumerable<Post>> GetAll()
    {
        try
        {
            // Return all posts from the database
            return await _db.Posts.Include(p => p.User).OrderByDescending(p => p.CreatedAt).ToListAsync(); 
        }
        catch (Exception e)
        {
            // Log the error message and return an empty list that will be handled in the controller
            _logger.LogError("[PostRepository] Post ToListAsync() failed when GetAll(), error message: {e}", e.Message);
            // Return an empty list to avoid null reference warnings in the controller
            return new List<Post>();
        }
    }
    public async Task<Post?> GetById(int id)
    {
        try
        {
            // Find the post by its Post ID
            return await _db.Posts.FindAsync(id);
        }
        catch (Exception e)
        {
            // Log the error message and return null
            _logger.LogError("[PostRepository] Post FindAsync() failed when GetById(), error message: {e}", e.Message);
            return null;
        }
    }
    public async Task<IEnumerable<Post>> GetPostsByUserId(int userId)
    {
        try
        {
            // Return all posts by the user ID from the database
            return await _db.Posts.Where(p => p.UserId == userId).Include(p => p.User).OrderByDescending(p => p.CreatedAt).ToListAsync();
        }
        catch (Exception e)
        {
            // Log the error message and return an empty list that will be handled in the controller
            _logger.LogError("[PostRepository] Post ToListAsync() failed when GetPostsByUserId(), error message: {e}", e.Message);
            return new List<Post>();
        }
    }
    public async Task<bool> Create(Post post)
    {
        // Get the AuthToken from the request cookies
        var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
        if (token == null)
        {
            // Log the error message and return false in case the token is null
            _logger.LogInformation("Token is null when creating post");
            _logger.LogError("[PostRepository] AuthToken is null when creating post");
            return false;
        }

        try
        {
            // Get the UserId from the token
            string UserId = _authService.GetUserIdFromToken(token);
            // Set the CreatedAt and UserId for the post
            post.CreatedAt = DateTime.Now;
            post.UserId = int.Parse(UserId);
            // Info log for debugging
            _logger.LogInformation("Post.UserId: {Post.UserId}", post.UserId);
            // Get the user from the database by UserId from post object "post.UserId"
            var User = await _db.Users.FindAsync(post.UserId);
            _logger.LogInformation("User: {User}", User);
            // Get user that the post belongs to
            post.User = User;

            if (User != null)
            {
                // Info log for debugging
                _logger.LogInformation("User is not null when creating post");
            }
            else
            {
                // Log the error message and return false in case the user is null
                _logger.LogError("[PostRepository] User is null when creating post");
                return false;
            }
            // List of posts for the user
            User.Posts ??= new List<Post>();
            User.Posts.Add(post);
            _logger.LogInformation("User.Posts: {User.Posts}", User.Posts);
            // Add the post to the database with the UserId
            _db.Posts.Add(post);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            // Log the error message and return false in case of an exception
            _logger.LogError("[PostRepository] post creation failed for item {@post}, error message: {e}", post, e.Message);
            return false;
        }
    }
    public async Task<bool> Delete(int id)
    {
        try
        {
            // Find the post by its Post ID
            var post = await _db.Posts.FindAsync(id);
            if (post == null)
            {
                return false;
            }
            // Get all comments for the post 
            var commnets = _db.Comments.Where(c => c.PostId == id);
            // Remove all comments for the post if it has any
            if (commnets.Any())
            {
                // Remove all comments which belong to the post
                _db.Comments.RemoveRange(commnets);
            }
            // Remove the post from the database
            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            // Log the error message and return false in case of an exception
            _logger.LogError("[PostRepository] post deletion failed for id {id}, error message: {e}", id, e.Message);
            return false;
        }
    }
    public async Task<bool> addposttoUser(Post post)
    {
        try
        {
            // Get the AuthToken from the request cookies
            var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
            if (token == null)
            {
                // Log the error message and return false in case the token is null
                _logger.LogError("[PostRepository] AuthToken is null when adding post to user");
                return false;
            }
            // Get the UserId from the token
            string UserId = _authService.GetUserIdFromToken(token);
            // Get the user from the database by UserId
            var user = await _db.Users.FindAsync(UserId);
            if (user == null)
            {
                // Log the error message and return false in case the user is null
                _logger.LogError("[PostRepository] User not found when adding post to user");
                return false;
            }
            if (user.Posts != null)
            {
                // Add the post to the user's posts collection
                user.Posts.Add(post);
            }
            else
            {
                // Log the error message and return false in case the user's posts collection is null
                _logger.LogError("[PostRepository] User's Posts collection is null when adding post to user");
                return false;
            }
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[PostRepository] post creation failed for item {@post}, error message: {e}", post, e.Message);
            return false;
        }
    }
    public async Task<bool> Update(Post post)
    {
        try
        {
            _logger.LogInformation("Post is [{Post}]", post.PostId);
            // Update the post in the database   
            _db.Posts.Update(post);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            // Handel the exception and return false
            _logger.LogError("[PostRepository] post update failed for item {@post}, error message: {e}", post, e.Message);
            return false;
        }
    }
}