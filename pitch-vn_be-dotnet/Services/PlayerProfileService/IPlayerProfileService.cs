using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PlayerProfile;

namespace pitch_vn_be_dotnet.Services.PlayerProfileService
{
    public interface IPlayerProfileService
    {
        Task<IEnumerable<PlayerProfile>> GetAllAsync();
        Task<PlayerProfile> GetByIdAsync(Guid id);
        Task<PlayerProfile> GetByUserIdAsync(Guid userId);
        Task<PlayerProfile> CreateAsync(CreatePlayerProfileDto dto);
        Task<PlayerProfile> UpdateAsync(Guid id, UpdatePlayerProfileDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
