using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Qulens.Models;
using Qulens.Services;

namespace Qulens.DAL.Profiles;

public class ProfileRepository : IProfileRepository
{
    private readonly QulensDb _db;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthService _authService;
    private readonly ILogger<ProfileRepository> _logger;
    public ProfileRepository(QulensDb context, IHttpContextAccessor httpContextAccessor, AuthService authService, ILogger<ProfileRepository> logger)
    {
        _db = context;
        _httpContextAccessor = httpContextAccessor;
        _authService = authService;
        _logger = logger;
        _authService = authService;
    }

    public async Task<bool> CreateProfile(User user)
    {
        if (user == null)
        {
            return false;
        }

        var profile = new Profile
        {
            UserId = user.UserId,
            User = user,
            ProfileName = user.UserName
        };

        try
        {
            _db.Profiles.Add(profile);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating a profile."); return false;
        }
    }

    // get the user connected to the requested profile
    public async Task<User?> GetUser()
    {
        var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
        if (token == null)
        {
            _logger.LogError("[ProfileRepository] AuthToken is null when getting user");
            return null;
        }
        string UserIdtoken = _authService.GetUserIdFromToken(token);
        var UserId = int.Parse(UserIdtoken);
        return await _db.Users.Where(u => u.UserId == UserId).FirstOrDefaultAsync() ?? throw new InvalidOperationException("User not found");
    }


    public async Task<Profile?> GetProfile()
    {
        var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];

        if (token == null)
        {
            _logger.LogError("[ProfileRepository] AuthToken is null when getting profile");
            return null;
        }
        string UserIdtoken = _authService.GetUserIdFromToken(token);
        var UserId = int.Parse(UserIdtoken);
        return await _db.Profiles
            .Include(p => p.User)
            .ThenInclude(u => u!.Posts)
            .Where(p => p.UserId == UserId)
            .FirstOrDefaultAsync() ?? throw new InvalidOperationException("Profile not found");

            
    }




    public async Task<IEnumerable<Profile>> GetAll()
    {
        try
        {
            // Return all profiles from the database
            return await _db.Profiles.ToListAsync();
        }
        catch (Exception e)
        {
            // handel the error and return an empty list that will be handled in the controller
            _logger.LogError(e, "[ProfileRepository] Error getting all profiles");
            // return an empty list that will be handled in the controller for evoiding the wornig message
            return new List<Profile>();
        }
    }
    public async Task<Profile?> GetById(int id)
    {
        try
        {
            // Find the profile by its profile ID
            return await _db.Profiles.FindAsync(id);
        }
        catch (Exception e)
        {
            // Log the error message and return null
            _logger.LogError(e, "[ProfileRepository] Error getting profile by id");
            return null;
        }
    }
    public async Task<Profile?> GetByUserId(int userId)
    {
        try
        {
            // Find the profile by its user ID
            return await _db.Profiles
                .Include(p => p.User)
                .Where(p => p.UserId == userId)
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            // Log the error message and return null
            _logger.LogError(e, "[ProfileRepository] Error getting profile by userId");
            return null;
        }
    }

    public async Task<IEnumerable<Profile>> SearchProfilesByNameAsync(string profileName)
    {
        // Return all profiles that contain the profileName in their ProfileName
        return await _db.Profiles
            .Where(p => p.ProfileName.ToLower().Contains(profileName.ToLower()))
            .ToListAsync();
    }
    public async Task<bool> UpdateProfile(Profile profile)
    {
        try
        {
            // Update the profile and set the ProfileUpdatedAt to the current date and time
            profile.ProfileUpdatedAt = DateTime.Now;
            _db.Profiles.Update(profile);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            // hadel the error and return false
            _logger.LogError(e, "[ProfileRepository] Error updating profile");
            return false;
        }

    }
    public async Task<bool> DeleteProfile(int id)
    {
        // Find the profile by its Profile ID
        var profile = await _db.Profiles.FindAsync(id);
        if (profile == null)
        {
            // handel the error and return false
            _logger.LogError("[ProfileRepository] Profile not found when deleting");
            return false;
        }
        // Find the user by the UserId
        var userId = profile.UserId;
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            _logger.LogError("[UserRepository] User not found when deleting profile");
            return false;
        }

        try
        {
            // Retrieve and delete all posts associated with the UserId
            var posts = _db.Posts.Where(p => p.UserId == userId);
            if (posts.Any())
            {
                _db.Posts.RemoveRange(posts);
            }

            // Retrieve and delete all comments associated with the UserId
            var comments = _db.Comments.Where(c => c.UserId == userId);
            if (comments.Any())
            {
                _db.Comments.RemoveRange(comments);
            }

            // Remove the user and profile
            _db.Users.Remove(user);
            _db.Profiles.Remove(profile);

            // Save changes to the database
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            // handel the error and return false
            _logger.LogError(e, "[ProfileRepository] Error deleting profile and related entities");
            return false;
        }
    }

}