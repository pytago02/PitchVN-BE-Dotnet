using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PostInteraction;
using pitch_vn_be_dotnet.Services.PostService;

namespace pitch_vn_be_dotnet.Services.PostInteractionService
{
    public class PostInteractionService : IPostInteractionService
    {
        private readonly AppDbContext _context;

        public PostInteractionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PostInteraction>> GetAllAsync(Viewer viewer)
        {
            return await VisibleComments(viewer).ToListAsync();
        }

        public async Task<PostInteraction?> GetByIdAsync(Guid id, Viewer viewer)
        {
            return await VisibleComments(viewer).FirstOrDefaultAsync(i => i.Id == id);
        }

        private IQueryable<PostInteraction> VisibleComments(Viewer viewer)
        {
            var visible = _context.VisiblePosts(viewer);
            return _context.PostInteractions.AsNoTracking().Where(i => visible.Any(p => p.Id == i.PostId));
        }

        public async Task<Guid?> GetPostAuthorIdAsync(Guid id)
        {
            return await _context.PostInteractions
                .Where(i => i.Id == id)
                .Join(_context.Posts, i => i.PostId, p => p.Id, (i, p) => p.AuthorId)
                .FirstOrDefaultAsync();
        }

        public async Task<PostInteraction?> CreateAsync(CreatePostInteractionDto dto, Viewer viewer)
        {
            if (!await _context.VisiblePosts(viewer).AnyAsync(p => p.Id == dto.PostId)) return null;

            var entity = new PostInteraction
            {
                PostId = dto.PostId,
                UserId = dto.UserId,
                Content = dto.Content,
                ReplyToId = dto.ReplyToId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
            };
            _context.PostInteractions.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<PostInteraction> UpdateContentAsync(Guid id, string content, Guid? updatedBy)
        {
            var entity = await _context.PostInteractions.FindAsync(id);
            if (entity == null) return null;

            entity.Content = content;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = updatedBy;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var postId = await _context.PostInteractions.Where(i => i.Id == id).Select(i => i.PostId).FirstOrDefaultAsync();
            // Khoá bài viết để các lượt xoá cùng lúc không làm sai số đếm và cây bình luận
            await _context.Database
                .SqlQuery<Guid>($"SELECT id FROM posts WHERE id = {postId} FOR UPDATE")
                .ToListAsync();

            var comment = await _context.PostInteractions.AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id && i.IsDeleted != true);
            if (comment == null) return false;

            if (await HasRepliesAsync(id))
            {
                await _context.PostInteractions.Where(i => i.Id == id).ExecuteUpdateAsync(s => s
                    .SetProperty(i => i.IsDeleted, true)
                    .SetProperty(i => i.Content, (string?)null)
                    .SetProperty(i => i.UserId, (Guid?)null)
                    .SetProperty(i => i.UpdatedAt, DateTime.UtcNow)
                    .SetProperty(i => i.UpdatedBy, deletedBy));
            }
            else
            {
                await _context.PostInteractions.Where(i => i.Id == id).ExecuteDeleteAsync();
                await RemoveEmptyPlaceholdersAsync(comment.ReplyToId);
            }

            var count = await _context.PostInteractions.CountAsync(i => i.PostId == postId && i.IsDeleted != true);
            await _context.Posts.Where(p => p.Id == postId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.CommentsCount, count));

            await transaction.CommitAsync();
            return true;
        }

        private Task<bool> HasRepliesAsync(Guid id)
        {
            return _context.PostInteractions.AnyAsync(i => i.ReplyToId == id);
        }

        /// <summary>Bình luận đã xoá chỉ còn giữ chỗ cho câu trả lời; hết câu trả lời thì bỏ hẳn, lần lượt lên trên.</summary>
        private async Task RemoveEmptyPlaceholdersAsync(Guid? id)
        {
            while (id != null)
            {
                var parent = await _context.PostInteractions.AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == id && i.IsDeleted == true);
                if (parent == null || await HasRepliesAsync(parent.Id)) return;

                await _context.PostInteractions.Where(i => i.Id == parent.Id).ExecuteDeleteAsync();
                id = parent.ReplyToId;
            }
        }
    }
}
