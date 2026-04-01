using Qulens.Models;
namespace Qulens.DAL;

public interface ILikeRepository
{
     Task<IEnumerable<Like>> GetAll();
     Task<Like?> GetByID(int id);
     Task<bool> Create(Like like);
//     Task<bool> Update(Like like);
//     Task<bool> Delete(int id);
}