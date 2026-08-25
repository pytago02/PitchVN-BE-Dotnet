using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TournamentMatche;

namespace pitch_vn_be_dotnet.Services.TournamentMatcheService
{
    public interface ITournamentMatcheService
    {
        Task<IEnumerable<TournamentMatche>> GetAllAsync();
        Task<TournamentMatche> GetByIdAsync(Guid id);
        Task<TournamentMatche> CreateAsync(CreateTournamentMatcheDto dto);
        Task<TournamentMatche> UpdateAsync(Guid id, UpdateTournamentMatcheDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
