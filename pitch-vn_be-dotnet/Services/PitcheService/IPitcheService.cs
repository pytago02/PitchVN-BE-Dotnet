using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Pitche;

namespace pitch_vn_be_dotnet.Services.PitcheService
{
    public interface IPitcheService
    {
        Task<IEnumerable<Pitche>> GetAllAsync();
        Task<Pitche> GetByIdAsync(Guid id);
        Task<Pitche> CreateAsync(CreatePitcheDto dto);
        Task<Pitche> UpdateAsync(Guid id, UpdatePitcheDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<Pitche>> SearchAsync(SearchPitcheDto dto);
    }
}
