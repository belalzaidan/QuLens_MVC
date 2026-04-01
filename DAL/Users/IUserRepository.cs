using Qulens.Models;

namespace Qulens.DAL.Users;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAll();
    Task<User?> GetByUsername(string username);
    Task<User?> GetByUsernameAndPassword(string username, string password);
     Task<User?> GetById(int id);
     Task Create(User user);
}