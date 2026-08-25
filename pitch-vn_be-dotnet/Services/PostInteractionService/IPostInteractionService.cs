using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PostInteraction;

namespace pitch_vn_be_dotnet.Services.PostInteractionService
{
    public interface IPostInteractionService
    {
        Task<IEnumerable<PostInteraction>> GetAllAsync();
        Task<PostInteraction> GetByIdAsync(Guid id);
        Task<PostInteraction> CreateAsync(CreatePostInteractionDto dto);
        Task<PostInteraction> UpdateAsync(Guid id, UpdatePostInteractionDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
