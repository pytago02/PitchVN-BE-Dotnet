using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TournamentMatche;

namespace pitch_vn_be_dotnet.Services.TournamentMatcheService
{
    public class TournamentMatcheService : ITournamentMatcheService
    {
        private readonly AppDbContext _context;

        public TournamentMatcheService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TournamentMatche>> GetAllAsync()
        {
            return await _context.TournamentMatches.ToListAsync();
        }

        public async Task<TournamentMatche> GetByIdAsync(Guid id)
        {
            return await _context.TournamentMatches.FindAsync(id);
        }

        public async Task<TournamentMatche> CreateAsync(CreateTournamentMatcheDto dto)
        {
            var entity = new TournamentMatche
            {
                TournamentId = dto.TournamentId,
                TeamAId = dto.TeamAId,
                TeamBId = dto.TeamBId,
                Stage = dto.Stage,
                RoundName = dto.RoundName,
                ScoreA = dto.ScoreA,
                ScoreB = dto.ScoreB,
                Status = dto.Status,
                MatchTime = dto.MatchTime,
                PitchName = dto.PitchName,
            };
            _context.TournamentMatches.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TournamentMatche> UpdateAsync(Guid id, UpdateTournamentMatcheDto dto)
        {
            var entity = await _context.TournamentMatches.FindAsync(id);
            if (entity == null) return null;

            entity.TournamentId = dto.TournamentId;
            entity.TeamAId = dto.TeamAId;
            entity.TeamBId = dto.TeamBId;
            entity.Stage = dto.Stage;
            entity.RoundName = dto.RoundName;
            entity.ScoreA = dto.ScoreA;
            entity.ScoreB = dto.ScoreB;
            entity.Status = dto.Status;
            entity.MatchTime = dto.MatchTime;
            entity.PitchName = dto.PitchName;

            _context.TournamentMatches.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.TournamentMatches.FindAsync(id);
            if (entity == null) return false;
            _context.TournamentMatches.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
