using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TournamentTeam;

namespace pitch_vn_be_dotnet.Services.TournamentTeamService
{
    public class TournamentTeamService : ITournamentTeamService
    {
        private readonly AppDbContext _context;

        public TournamentTeamService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TournamentTeam>> GetAllAsync()
        {
            return await _context.TournamentTeams.ToListAsync();
        }

        public async Task<TournamentTeam> CreateAsync(CreateTournamentTeamDto dto)
        {
            var entity = new TournamentTeam
            {
                TournamentId = dto.TournamentId,
                TeamId = dto.TeamId,
                GroupName = dto.GroupName,
            };
            _context.TournamentTeams.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
