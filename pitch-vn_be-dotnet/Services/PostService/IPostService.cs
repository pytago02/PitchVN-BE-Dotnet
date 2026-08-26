using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Post;

namespace pitch_vn_be_dotnet.Services.PostService
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllAsync();
        Task<Post> GetByIdAsync(Guid id);
        Task<Post> CreateAsync(CreatePostDto dto);
        Task<Post> UpdateAsync(Guid id, UpdatePostDto dto);
        Task<bool> DeleteAsync(Guid id);

        Task<(bool success, bool isLiked)> LikePostAsync(Guid postId, Guid userId);
        Task<(bool success, bool isLiked)> UnlikePostAsync(Guid postId, Guid userId);
        Task<bool> HasUserLikedAsync(Guid postId, Guid userId);
        Task<bool> CommentPostAsync(Guid id, string content, Guid userId, Guid? replyToId = null);
        Task<bool> RepostAsync(Guid id);
        Task<bool> ShareAsync(Guid id);
    }
}
