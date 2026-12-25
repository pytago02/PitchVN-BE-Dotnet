using System;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<IEnumerable<Post>> GetAllAsync(Viewer viewer)
        {
            // Mới nhất lên đầu; bài cũ không có ngày nằm cuối
            return await _context.VisiblePosts(viewer)
                .AsNoTracking()
                .OrderBy(p => p.CreatedAt == null)
                .ThenByDescending(p => p.CreatedAt)
                .ThenBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(Guid id, Viewer viewer)
        {
            return await _context.VisiblePosts(viewer).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Post> CreateAsync(CreatePostDto dto, Guid authorId)
        {
            var now = DateTime.UtcNow;
            var entity = new Post
            {
                AuthorId = authorId,
                AuthorType = dto.AuthorType ?? "player",
                PostTypeId = dto.PostTypeId,
                Content = dto.Content,
                Images = dto.Images,
                QuotedPostId = dto.QuotedPostId,
                Visibility = dto.Visibility ?? PostVisibility.Public,
                Location = dto.Location,
                District = dto.District,
                City = dto.City,
                ReachScore = 0,
                LikesCount = 0,
                CommentsCount = 0,
                RepostsCount = 0,
                SharesCount = 0,
                CreatedAt = now,
                UpdatedAt = now,
                UpdatedBy = authorId,
                IsDeleted = false,
            };
            _context.Posts.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Post> UpdateAsync(Guid id, UpdatePostDto dto, Guid? updatedBy)
        {
            var entity = await _context.Posts.FindAsync(id);
            if (entity == null) return null;

            // Không cho đổi tác giả và các số đếm qua API sửa bài
            entity.Content = dto.Content ?? entity.Content;
            entity.Images = dto.Images ?? entity.Images;
            entity.Visibility = dto.Visibility ?? entity.Visibility;
            entity.Location = dto.Location ?? entity.Location;
            entity.District = dto.District ?? entity.District;
            entity.City = dto.City ?? entity.City;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = updatedBy;

            // Không gọi Posts.Update: chỉ lưu cột vừa đổi, để không ghi đè số đếm đang tăng
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var deleted = await _context.Posts.Where(p => p.Id == id).ExecuteDeleteAsync();
            if (deleted == 0) return false;
            await _context.PostReposts.Where(r => r.PostId == id).ExecuteDeleteAsync();
            await _context.PostLikes.Where(l => l.PostId == id).ExecuteDeleteAsync();
            await _context.PostInteractions.Where(i => i.PostId == id).ExecuteDeleteAsync();

            await transaction.CommitAsync();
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

        public async Task<IEnumerable<PostRepost>> GetRepostsAsync(Viewer viewer)
        {
            var visible = _context.VisiblePosts(viewer);
            return await _context.PostReposts
                .AsNoTracking()
                .Where(r => visible.Any(p => p.Id == r.PostId))
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<int?> SetRepostedAsync(Guid postId, Guid userId, bool reposted)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            // Khoá bài viết để số đếm đúng khi nhiều người cùng đăng lại
            var locked = await _context.Database
                .SqlQuery<Guid>($"SELECT id FROM posts WHERE id = {postId} FOR UPDATE")
                .ToListAsync();
            if (locked.Count == 0) return null;

            if (reposted)
            {
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"INSERT INTO post_reposts (post_id, user_id, created_at) VALUES ({postId}, {userId}, {DateTime.UtcNow}) ON CONFLICT DO NOTHING");
            }
            else
            {
                await _context.PostReposts
                    .Where(r => r.PostId == postId && r.UserId == userId)
                    .ExecuteDeleteAsync();
            }

            var count = await _context.PostReposts.CountAsync(r => r.PostId == postId);
            await _context.Posts.Where(p => p.Id == postId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.RepostsCount, count));

            await transaction.CommitAsync();
            return count;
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
