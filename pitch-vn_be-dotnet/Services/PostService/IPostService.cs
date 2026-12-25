using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Post;

namespace pitch_vn_be_dotnet.Services.PostService
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllAsync(Viewer viewer);
        /// <returns>null nếu không có bài viết hoặc người xem không có quyền xem.</returns>
        Task<Post?> GetByIdAsync(Guid id, Viewer viewer);
        Task<Post> CreateAsync(CreatePostDto dto, Guid authorId);
        /// <summary>Trường nào không gửi (null) thì giữ nguyên.</summary>
        Task<Post> UpdateAsync(Guid id, UpdatePostDto dto, Guid? updatedBy);
        Task<bool> DeleteAsync(Guid id);

        Task<(bool success, bool isLiked)> LikePostAsync(Guid postId, Guid userId);
        Task<(bool success, bool isLiked)> UnlikePostAsync(Guid postId, Guid userId);
        Task<bool> HasUserLikedAsync(Guid postId, Guid userId);
        Task<bool> CommentPostAsync(Guid id, string content, Guid userId, Guid? replyToId = null);
        Task<IEnumerable<PostRepost>> GetRepostsAsync(Viewer viewer);
        /// <returns>Số lượt đăng lại sau khi đổi, null nếu không có bài viết này.</returns>
        Task<int?> SetRepostedAsync(Guid postId, Guid userId, bool reposted);
        Task<bool> ShareAsync(Guid id);
    }
}
