using testowy.Helpers;
using testowy.Models;

namespace testowy.Interfaces
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetAllAsync(CommentQuery query);
        Task<Comment?> GetByIdAsync(int id);
        Task<Comment?> CreateAsync(Comment comment);
        Task<Comment?> UpdateAsync(int id, Comment comment);
        Task<Comment?> DeleteAsync(int id);
    }
}
