using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Team;

namespace pitch_vn_be_dotnet.Services.TeamService
{
    public class TeamService : ITeamService
    {
        private readonly AppDbContext _context;

        public TeamService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Team>> GetAllAsync()
        {
            return await _context.Teams.ToListAsync();
        }

        public async Task<Team> GetByIdAsync(Guid id)
        {
            return await _context.Teams.FindAsync(id);
        }

        public async Task<Team> CreateAsync(CreateTeamDto dto)
        {
            var entity = new Team
            {
                CaptainId = dto.CaptainId,
                Name = dto.Name,
                Logo = dto.Logo,
                District = dto.District,
                City = dto.City,
                HomePitch = dto.HomePitch,
                MainKitColor = dto.MainKitColor,
                SubKitColor = dto.SubKitColor,
                RankId = dto.RankId,
                EloScore = dto.EloScore,
                TotalMatches = dto.TotalMatches,
                Wins = dto.Wins,
                Draws = dto.Draws,
                Losses = dto.Losses,
                FairPlayRating = dto.FairPlayRating,
                Description = dto.Description,
            };
            _context.Teams.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Team> UpdateAsync(Guid id, UpdateTeamDto dto)
        {
            var entity = await _context.Teams.FindAsync(id);
            if (entity == null) return null;

            entity.CaptainId = dto.CaptainId;
            entity.Name = dto.Name;
            entity.Logo = dto.Logo;
            entity.District = dto.District;
            entity.City = dto.City;
            entity.HomePitch = dto.HomePitch;
            entity.MainKitColor = dto.MainKitColor;
            entity.SubKitColor = dto.SubKitColor;
            entity.RankId = dto.RankId;
            entity.EloScore = dto.EloScore;
            entity.TotalMatches = dto.TotalMatches;
            entity.Wins = dto.Wins;
            entity.Draws = dto.Draws;
            entity.Losses = dto.Losses;
            entity.FairPlayRating = dto.FairPlayRating;
            entity.Description = dto.Description;

            _context.Teams.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Teams.FindAsync(id);
            if (entity == null) return false;
            _context.Teams.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}



