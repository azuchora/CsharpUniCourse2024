using Azure.Core;
using Microsoft.EntityFrameworkCore;
using testowy.Data;
using testowy.Extensions;
using testowy.Helpers;
using testowy.Interfaces;
using testowy.Model;
using testowy.Models;

namespace testowy.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDBContext _context;
        public CommentRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Comment?> CreateAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment?> DeleteAsync(int id)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);

            if (comment is null) return null;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<List<Comment>> GetAllAsync(CommentQuery query)
        {
            var comments = _context.Comments.Include(a => a.User).AsQueryable();
            if(!string.IsNullOrWhiteSpace(query.Name))
                comments = comments.Where(c => c.Stock!.Name == query.Name);

            comments = comments.OrderByPropertyName(nameof(Comment.Id), query.SortDirection);

            return await comments.ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments.Include(a => a.User).FirstOrDefaultAsync(c => c.Id == id); 
        }

        public async Task<Comment?> UpdateAsync(int id, Comment comment)
        {
            var existingComment = await _context.Comments.FindAsync(id);

            if (existingComment is null)
                return null;

            _context.Entry(existingComment).CurrentValues.SetValues(comment);
            await _context.SaveChangesAsync();

            return existingComment;
        }
    }
}
