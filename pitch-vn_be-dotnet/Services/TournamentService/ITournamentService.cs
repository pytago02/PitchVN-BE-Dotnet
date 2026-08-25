using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Tournament;

namespace pitch_vn_be_dotnet.Services.TournamentService
{
    public interface ITournamentService
    {
        Task<IEnumerable<Tournament>> GetAllAsync();
        Task<Tournament> GetByIdAsync(Guid id);
        Task<Tournament> CreateAsync(CreateTournamentDto dto);
        Task<Tournament> UpdateAsync(Guid id, UpdateTournamentDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
