using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TournamentTeam;

namespace pitch_vn_be_dotnet.Services.TournamentTeamService
{
    public interface ITournamentTeamService
    {
        Task<IEnumerable<TournamentTeam>> GetAllAsync();
        Task<TournamentTeam> CreateAsync(CreateTournamentTeamDto dto);
    }
}
