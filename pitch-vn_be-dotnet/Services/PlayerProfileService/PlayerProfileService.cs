using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PlayerProfile;

namespace pitch_vn_be_dotnet.Services.PlayerProfileService
{
    public class PlayerProfileService : IPlayerProfileService
    {
        private readonly AppDbContext _context;

        public PlayerProfileService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PlayerProfile>> GetAllAsync()
        {
            return await _context.PlayerProfiles.ToListAsync();
        }

        public async Task<PlayerProfile> GetByIdAsync(Guid id)
        {
            return await _context.PlayerProfiles.FindAsync(id);
        }

        public async Task<PlayerProfile> GetByUserIdAsync(Guid userId)
        {
            return await _context.PlayerProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<PlayerProfile> CreateAsync(CreatePlayerProfileDto dto)
        {
            var entity = new PlayerProfile
            {
                UserId = dto.UserId,
                Name = dto.Name,
                Avatar = dto.Avatar,
                CoverPhoto = dto.CoverPhoto,
                Bio = dto.Bio,
                FootId = dto.FootId,
                ProvinceId = dto.ProvinceId,
                DistrictId = dto.DistrictId,
                WardId = dto.WardId,
                RankId = dto.RankId,
                EloScore = dto.EloScore,
                MatchesPlayed = dto.MatchesPlayed,
                MatchesWon = dto.MatchesWon,
                FollowersCount = dto.FollowersCount,
                FollowingCount = dto.FollowingCount,
                SocialLinks = !string.IsNullOrWhiteSpace(dto.SocialLinks) ? System.Text.Json.JsonDocument.Parse(dto.SocialLinks) : null,
                IsPrivate = dto.IsPrivate,
            };
            _context.PlayerProfiles.Add(entity);
            await _context.SaveChangesAsync();

            // Lưu vị trí thi đấu vào bảng join player_positions
            if (dto.PositionIds != null && dto.PositionIds.Count > 0)
            {
                foreach (var positionId in dto.PositionIds)
                {
                    await _context.Database.ExecuteSqlRawAsync(
                        "INSERT INTO player_positions (player_profile_id, position_id) VALUES (@p0, @p1) ON CONFLICT DO NOTHING",
                        entity.Id, positionId);
                }
            }

            return entity;
        }

        public async Task<PlayerProfile> UpdateAsync(Guid id, UpdatePlayerProfileDto dto)
        {
            var entity = await _context.PlayerProfiles.FindAsync(id);
            if (entity == null) return null;

            entity.UserId = dto.UserId;
            entity.Name = dto.Name;
            entity.Avatar = dto.Avatar;
            entity.CoverPhoto = dto.CoverPhoto;
            entity.Bio = dto.Bio;
// entity.PositionIds = dto.PositionIds;
            entity.FootId = dto.FootId;
            entity.ProvinceId = dto.ProvinceId;
            entity.DistrictId = dto.DistrictId;
            entity.WardId = dto.WardId;
            entity.RankId = dto.RankId;
            entity.EloScore = dto.EloScore;
            entity.MatchesPlayed = dto.MatchesPlayed;
            entity.MatchesWon = dto.MatchesWon;
            entity.FollowersCount = dto.FollowersCount;
            entity.FollowingCount = dto.FollowingCount;
            entity.SocialLinks = !string.IsNullOrWhiteSpace(dto.SocialLinks) ? System.Text.Json.JsonDocument.Parse(dto.SocialLinks) : null;
            entity.IsPrivate = dto.IsPrivate;

            _context.PlayerProfiles.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.PlayerProfiles.FindAsync(id);
            if (entity == null) return false;
            _context.PlayerProfiles.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}





