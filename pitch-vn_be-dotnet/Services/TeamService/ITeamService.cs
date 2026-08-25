using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Team;

namespace pitch_vn_be_dotnet.Services.TeamService
{
    public interface ITeamService
    {
        Task<IEnumerable<Team>> GetAllAsync();
        Task<Team> GetByIdAsync(Guid id);
        Task<Team> CreateAsync(CreateTeamDto dto);
        Task<Team> UpdateAsync(Guid id, UpdateTeamDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
