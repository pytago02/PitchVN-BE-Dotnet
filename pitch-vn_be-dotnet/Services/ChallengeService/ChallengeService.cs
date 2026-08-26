using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Challenge;

namespace pitch_vn_be_dotnet.Services.ChallengeService
{
    public class ChallengeService : IChallengeService
    {
        private readonly AppDbContext _context;

        public ChallengeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Challenge>> GetAllAsync()
        {
            return await _context.Challenges
                .Include(challenge => challenge.Pitch)
                .ToListAsync();
        }

        public async Task<Challenge> GetByIdAsync(Guid id)
        {
            return await _context.Challenges
                .Include(challenge => challenge.Pitch)
                .FirstOrDefaultAsync(challenge => challenge.Id == id);
        }

        public async Task<Challenge> CreateAsync(CreateChallengeDto dto)
        {
            var entity = new Challenge
            {
                ChallengeTypeId = dto.ChallengeTypeId ?? Guid.Empty,
                ChallengeIndividualSubtypeId = dto.ChallengeIndividualSubtypeId,
                CreatorTeamId = dto.CreatorTeamId,
                CreatorUserId = dto.CreatorUserId,
                Title = dto.Title,
                ChallengeFormatId = dto.ChallengeFormatId ?? Guid.Empty,
                MatchDate = dto.MatchDate,
                MatchTime = dto.MatchTime,
                PitchId = dto.PitchId,
                District = dto.District,
                ChallengeFeeSplitId = dto.ChallengeFeeSplitId,
                EstimatedPrice = dto.EstimatedPrice,
                NeededSlots = dto.NeededSlots,
                Note = dto.Note,
                HasPitchAlready = dto.PitchId.HasValue,
                Status = dto.Status,
                ApplicantsCount = dto.ApplicantsCount,
            };
            _context.Challenges.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Challenge> UpdateAsync(Guid id, UpdateChallengeDto dto)
        {
            var entity = await _context.Challenges.FindAsync(id);
            if (entity == null) return null;
// entity.ChallengeTypeId = dto.ChallengeTypeId ?? Guid.Empty;
// entity.ChallengeIndividualSubtypeId = dto.ChallengeIndividualSubtypeId;
            entity.CreatorTeamId = dto.CreatorTeamId;
            entity.CreatorUserId = dto.CreatorUserId;
            entity.Title = dto.Title;
// entity.ChallengeFormatId = dto.ChallengeFormatId ?? Guid.Empty;
            entity.MatchDate = dto.MatchDate;
            entity.MatchTime = dto.MatchTime;
            entity.PitchId = dto.PitchId;
            entity.District = dto.District;
// entity.ChallengeFeeSplitId = dto.ChallengeFeeSplitId;
            entity.EstimatedPrice = dto.EstimatedPrice;
            entity.NeededSlots = dto.NeededSlots;
            entity.Note = dto.Note;
            entity.HasPitchAlready = dto.PitchId.HasValue;
            entity.Status = dto.Status;
            entity.ApplicantsCount = dto.ApplicantsCount;

            _context.Challenges.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Challenges.FindAsync(id);
            if (entity == null) return false;
            _context.Challenges.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}




