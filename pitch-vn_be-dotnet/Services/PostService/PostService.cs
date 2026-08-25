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
    }
}



