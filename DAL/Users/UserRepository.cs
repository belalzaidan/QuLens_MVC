using Microsoft.EntityFrameworkCore;

using Qulens.Models;

namespace Qulens.DAL.Users;

public class UserRepository : IUserRepository
{
    private readonly QulensDb _db;
    private readonly ILogger<UserRepository> _logger;
    public UserRepository(QulensDb context, ILogger<UserRepository> logger)
    {
        _db = context;
        _logger = logger;
    }

    public async Task<IEnumerable<User>> GetAll()
    {
        try
        {
            return await _db.Users.ToListAsync();
        }
        catch (Exception e)
        {
            // handle the exception
            _logger.LogError("[UserRepository] User ToListAsync() failed when GetAll(), error message: {e}", e.Message);
            // return an empty list that will be handled in the controller for evoiding the wornig message
            return new List<User>();
        }
    }
    public async Task<User?> GetById(int id)
    {
        try
        {
            // return the user with the specified id
            return await _db.Users.FindAsync(id);
        }
        catch (Exception e)
        {
            // handle the exception
            _logger.LogError("[UserRepository] User FindAsync() failed when GetById(), error message: {e}", e.Message);
            return null;
        }
    }
    public async Task Create(User user)
    {
        try
        {
            // set the user's creation date
            user.UserCreatedAt = DateTime.Now;
            // create an empty list of posts for the user
            user.Posts = new List<Post>();
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            // handle the exception
            _logger.LogError("[UserRepository] User Add() failed when Create(), error message: {e}", e.Message);
        }
    }
    public async Task<User?> GetByUsernameAndPassword(string username, string password)
    {
        try
        {
            // return the user with the specified username and password
            return await _db.Users
            .FirstOrDefaultAsync(u => u.UserName == username && u.Password == password);
        }
        catch (Exception e)
        {
            // handle the exception
            _logger.LogError("[UserRepository] User FirstOrDefaultAsync() failed when GetByUsernameAndPassword(), error message: {e}", e.Message);
            return null;
        }
    }
    public async Task<User?> GetByUsername(string username)
    {
        try
        {
            // return the user with the specified username
            return await _db.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }
        catch (Exception e)
        {
            // handle the exception
            _logger.LogError("[UserRepository] User FirstOrDefaultAsync() failed when GetByUsername(), error message: {e}", e.Message);
            return null;
        }
    }

}