using WebApplication1.DTOs.Comment;
using WebApplication1.Models;

namespace WebApplication1.Interfaces
{
    public interface ICommentRepository
    {
        public Task<List<Comment>> GetAllCommentsAsync();
        public Task<Comment?> GetCommentByIdAsync(int id);

        public Task<Comment> CreateCommentAsync(CreateCommentRequestDto commentDto, int stockId);
        public Task<Comment> UpdateCommentAsync(Comment commentModel, int id);

        public Task<Comment> DeleteCommentAsync(int id);
    }
}
