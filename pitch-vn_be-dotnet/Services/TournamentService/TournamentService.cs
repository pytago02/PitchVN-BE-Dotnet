using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Tournament;

namespace pitch_vn_be_dotnet.Services.TournamentService
{
    public class TournamentService : ITournamentService
    {
        private readonly AppDbContext _context;

        public TournamentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tournament>> GetAllAsync()
        {
            return await _context.Tournaments.ToListAsync();
        }

        public async Task<Tournament> GetByIdAsync(Guid id)
        {
            return await _context.Tournaments.FindAsync(id);
        }

        public async Task<Tournament> CreateAsync(CreateTournamentDto dto)
        {
            var entity = new Tournament
            {
                Name = dto.Name,
                TournamentFormatId = dto.TournamentFormatId ?? Guid.Empty,
                Status = dto.Status,
                MinRank = dto.MinRank,
                Fee = dto.Fee,
                Prize = dto.Prize,
                Location = dto.Location,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                OrganizerId = dto.OrganizerId,
                MaxTeams = dto.MaxTeams,
            };
            _context.Tournaments.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Tournament> UpdateAsync(Guid id, UpdateTournamentDto dto)
        {
            var entity = await _context.Tournaments.FindAsync(id);
            if (entity == null) return null;

            entity.Name = dto.Name;
// entity.TournamentFormatId = dto.TournamentFormatId ?? Guid.Empty;
            entity.Status = dto.Status;
            entity.MinRank = dto.MinRank;
            entity.Fee = dto.Fee;
            entity.Prize = dto.Prize;
            entity.Location = dto.Location;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.OrganizerId = dto.OrganizerId;
            entity.MaxTeams = dto.MaxTeams;

            _context.Tournaments.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Tournaments.FindAsync(id);
            if (entity == null) return false;
            _context.Tournaments.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}




