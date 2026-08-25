using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.SubPitche;

namespace pitch_vn_be_dotnet.Services.SubPitcheService
{
    public interface ISubPitcheService
    {
        Task<IEnumerable<SubPitche>> GetAllAsync();
        Task<SubPitche> GetByIdAsync(Guid id);
        Task<SubPitche> CreateAsync(CreateSubPitcheDto dto);
        Task<SubPitche> UpdateAsync(Guid id, UpdateSubPitcheDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
