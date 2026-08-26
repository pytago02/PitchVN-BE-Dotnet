using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PostInteraction;

namespace pitch_vn_be_dotnet.Services.PostInteractionService
{
    public class PostInteractionService : IPostInteractionService
    {
        private readonly AppDbContext _context;

        public PostInteractionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PostInteraction>> GetAllAsync()
        {
            return await _context.PostInteractions.ToListAsync();
        }

        public async Task<PostInteraction> GetByIdAsync(Guid id)
        {
            return await _context.PostInteractions.FindAsync(id);
        }

        public async Task<PostInteraction> CreateAsync(CreatePostInteractionDto dto)
        {
            var entity = new PostInteraction
            {
                PostId = dto.PostId,
                UserId = dto.UserId,
                Content = dto.Content,
                ReplyToId = dto.ReplyToId,
            };
            _context.PostInteractions.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<PostInteraction> UpdateAsync(Guid id, UpdatePostInteractionDto dto)
        {
            var entity = await _context.PostInteractions.FindAsync(id);
            if (entity == null) return null;

            entity.PostId = dto.PostId;
            entity.UserId = dto.UserId;
            entity.Content = dto.Content;
            entity.ReplyToId = dto.ReplyToId;

            _context.PostInteractions.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.PostInteractions.FindAsync(id);
            if (entity == null) return false;
            
            _context.PostInteractions.Remove(entity);
            
            if (entity.PostId.HasValue)
            {
                var post = await _context.Posts.FindAsync(entity.PostId.Value);
                if (post != null)
                {
                    post.CommentsCount = Math.Max(0, (post.CommentsCount ?? 0) - 1);
                }
            }
            
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
