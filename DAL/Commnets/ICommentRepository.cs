using Qulens.Models;
namespace Qulens.DAL.Comments;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>?> GetAll();
    Task<Comment?> GetByID(int id);
    Task<List<Comment>?> GetCommentsByPostId(int postId);
    Task<bool> Create(Comment comment, int postId);
}