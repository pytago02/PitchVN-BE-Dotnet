using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Post;

namespace pitch_vn_be_dotnet.Services.PostService
{
    public class PostService : IPostService
    {
        private readonly AppDbContext _context;

        public PostService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Post>> GetAllAsync()
        {
            return await _context.Posts.ToListAsync();
        }

        public async Task<Post> GetByIdAsync(Guid id)
        {
            return await _context.Posts.FindAsync(id);
        }

        public async Task<Post> CreateAsync(CreatePostDto dto)
        {
            var entity = new Post
            {
                AuthorId = dto.AuthorId,
                AuthorType = dto.AuthorType,
                PostTypeId = dto.PostTypeId,
                Content = dto.Content,
                Images = dto.Images,
                Location = dto.Location,
                District = dto.District,
                City = dto.City,
                ReachScore = dto.ReachScore,
                LikesCount = dto.LikesCount,
                CommentsCount = dto.CommentsCount,
                RepostsCount = dto.RepostsCount,
                SharesCount = dto.SharesCount,
            };
            _context.Posts.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Post> UpdateAsync(Guid id, UpdatePostDto dto)
        {
            var entity = await _context.Posts.FindAsync(id);
            if (entity == null) return null;

            entity.AuthorId = dto.AuthorId;
            entity.AuthorType = dto.AuthorType;
// entity.PostTypeId = dto.PostTypeId;
            entity.Content = dto.Content;
            entity.Images = dto.Images;
            entity.Location = dto.Location;
            entity.District = dto.District;
            entity.City = dto.City;
            entity.ReachScore = dto.ReachScore;
            entity.LikesCount = dto.LikesCount;
            entity.CommentsCount = dto.CommentsCount;
            entity.RepostsCount = dto.RepostsCount;
            entity.SharesCount = dto.SharesCount;

            _context.Posts.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Posts.FindAsync(id);
            if (entity == null) return false;
            _context.Posts.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // ── Like / Unlike with PostLikes table ─────────────────

        public async Task<(bool success, bool isLiked)> LikePostAsync(Guid postId, Guid userId)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return (false, false);

            // Check if already liked
            var existing = await _context.PostLikes
                .FirstOrDefaultAsync(pl => pl.PostId == postId && pl.UserId == userId);

            if (existing != null)
            {
                // Already liked - return current state (idempotent)
                return (true, true);
            }

            // Add like record
            _context.PostLikes.Add(new PostLike
            {
                Id = Guid.NewGuid(),
                PostId = postId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            });

            post.LikesCount = (post.LikesCount ?? 0) + 1;
            _context.Entry(post).Property(p => p.LikesCount).IsModified = true;
            await _context.SaveChangesAsync();
            return (true, true);
        }

        public async Task<(bool success, bool isLiked)> UnlikePostAsync(Guid postId, Guid userId)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return (false, false);

            var existing = await _context.PostLikes
                .FirstOrDefaultAsync(pl => pl.PostId == postId && pl.UserId == userId);

            if (existing == null)
            {
                // Not liked - idempotent
                return (true, false);
            }

            _context.PostLikes.Remove(existing);
            post.LikesCount = Math.Max(0, (post.LikesCount ?? 0) - 1);
            _context.Entry(post).Property(p => p.LikesCount).IsModified = true;
            await _context.SaveChangesAsync();
            return (true, false);
        }

        public async Task<bool> HasUserLikedAsync(Guid postId, Guid userId)
        {
            return await _context.PostLikes
                .AnyAsync(pl => pl.PostId == postId && pl.UserId == userId);
        }

        public async Task<bool> CommentPostAsync(Guid id, string content, Guid userId, Guid? replyToId = null)
        {
            var entity = await _context.Posts.FindAsync(id);
            if (entity == null) return false;

            var interaction = new PostInteraction
            {
                Id = Guid.NewGuid(),
                PostId = id,
                UserId = userId,
                Content = content,
                ReplyToId = replyToId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.PostInteractions.Add(interaction);

            entity.CommentsCount = (entity.CommentsCount ?? 0) + 1;
            _context.Entry(entity).Property(p => p.CommentsCount).IsModified = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RepostAsync(Guid id)
        {
            var entity = await _context.Posts.FindAsync(id);
            if (entity == null) return false;

            entity.RepostsCount = (entity.RepostsCount ?? 0) + 1;
            _context.Entry(entity).Property(p => p.RepostsCount).IsModified = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ShareAsync(Guid id)
        {
            var entity = await _context.Posts.FindAsync(id);
            if (entity == null) return false;

            entity.SharesCount = (entity.SharesCount ?? 0) + 1;
            _context.Entry(entity).Property(p => p.SharesCount).IsModified = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
