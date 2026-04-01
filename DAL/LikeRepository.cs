using Microsoft.EntityFrameworkCore;

using Qulens.Models;
using Qulens.Services; // Assuming AuthService is in the Qulens.Services namespace
 // Assuming ILikeRepository is in the Qulens.Interfaces namespace

namespace Qulens.DAL;

public class LikeRepository : ILikeRepository
{

    private readonly QulensDb _db;
    private readonly ILogger<LikeRepository> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthService _authService;

    public LikeRepository(QulensDb db, ILogger<LikeRepository> logger, IHttpContextAccessor httpContextAccessor, AuthService authService)
    {
        _db = db;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _authService = authService;
    }

    public async Task<IEnumerable<Like>> GetAll()
    {
        try
        {
            return await _db.Likes.ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[LikeRepository] Like ToListAsync() failed when GetAll(), error message: {e}", e.Message);
            // return an empty list that will be handled in the controller
            // Reson fot thet to invode the wornig message in the controller
            return new List<Like>();
        }
    }
    public async Task<Like?> GetByID(int id)
    {
        try
        {
            return await _db.Likes.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError("[LikeRepository] Like FindAsync() failed when GetByID(), error message: {e}", e.Message);
            return null;
        }
    }
    public async Task<bool> Create(Like like)
    {
        var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
        if (token == null)
        {
            _logger.LogError("[LikeRepository] AuthToken is null when creating like");
            // redirect to login page
            return false;
        }

        try
        {
            string UserId = _authService.GetUserIdFromToken(token);
            like.UserId = int.Parse(UserId);
            like.User = await _db.Users.FindAsync(like.UserId);
            _logger.LogInformation("UserId: {UserId}", UserId);
            _db.Likes.Add(like);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[LikeRepository] Like AddAsync() failed when Create(), error message: {e}", e.Message);
            return false;
        }
    }

}