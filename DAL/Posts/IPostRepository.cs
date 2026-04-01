using Microsoft.EntityFrameworkCore;
using Qulens.Models;

namespace Qulens.DAL.Posts;

public interface IPostRepository
{
    Task<IEnumerable<Post>> GetAll();
     Task<Post?> GetById(int id);
     Task<bool> Create(Post post);
     Task<bool> Update(Post post);
     Task<bool> Delete(int id);    
     Task<bool> addposttoUser(Post post);
     Task <IEnumerable<Post>> GetPostsByUserId(int userId);


}