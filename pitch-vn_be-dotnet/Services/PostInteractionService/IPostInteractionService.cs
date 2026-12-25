using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PostInteraction;
using pitch_vn_be_dotnet.Services.PostService;

namespace pitch_vn_be_dotnet.Services.PostInteractionService
{
    public interface IPostInteractionService
    {
        /// <summary>Chỉ trả bình luận của những bài người xem được phép xem.</summary>
        Task<IEnumerable<PostInteraction>> GetAllAsync(Viewer viewer);
        Task<PostInteraction?> GetByIdAsync(Guid id, Viewer viewer);
        /// <returns>Người viết bài chứa bình luận này.</returns>
        Task<Guid?> GetPostAuthorIdAsync(Guid id);
        /// <returns>null nếu không có bài viết hoặc người viết không được xem bài đó.</returns>
        Task<PostInteraction?> CreateAsync(CreatePostInteractionDto dto, Viewer viewer);
        Task<PostInteraction> UpdateContentAsync(Guid id, string content, Guid? updatedBy);
        /// <summary>Bình luận đã có người trả lời thì chỉ xoá nội dung và người viết, để giữ các câu trả lời.</summary>
        Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    }
}
