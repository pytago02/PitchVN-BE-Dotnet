using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Challenge;

namespace pitch_vn_be_dotnet.Services.ChallengeService
{
    public interface IChallengeService
    {
        Task<IEnumerable<Challenge>> GetAllAsync();
        Task<Challenge> GetByIdAsync(Guid id);
        Task<Challenge> CreateAsync(CreateChallengeDto dto);
        Task<Challenge> UpdateAsync(Guid id, UpdateChallengeDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
