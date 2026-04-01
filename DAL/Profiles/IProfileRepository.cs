using Microsoft.EntityFrameworkCore;
using Qulens.Models;

namespace Qulens.DAL.Profiles;

public interface IProfileRepository
{
    Task<bool> CreateProfile(User user);
    Task<Profile?> GetProfile();
    Task<IEnumerable<Profile>> GetAll();
    Task<User?> GetUser();
    Task<Profile?> GetById(int id);
    Task<Profile?> GetByUserId(int userId);
    Task<IEnumerable<Profile>> SearchProfilesByNameAsync(string profileName);
    Task<bool> UpdateProfile(Profile profile);
    Task<bool> DeleteProfile(int id);
}
