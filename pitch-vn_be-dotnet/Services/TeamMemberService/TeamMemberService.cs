using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TeamMember;

namespace pitch_vn_be_dotnet.Services.TeamMemberService
{
    public class TeamMemberService : ITeamMemberService
    {
        private readonly AppDbContext _context;

        public TeamMemberService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TeamMember>> GetAllAsync()
        {
            return await _context.TeamMembers.ToListAsync();
        }

        public async Task<TeamMember> GetByIdAsync(Guid id)
        {
            return await _context.TeamMembers.FindAsync(id);
        }

        public async Task<TeamMember> CreateAsync(CreateTeamMemberDto dto)
        {
            var entity = new TeamMember
            {
                TeamId = dto.TeamId,
                PlayerId = dto.PlayerId,
                Role = dto.Role,
                JerseyNumber = dto.JerseyNumber,
                JoinedAt = dto.JoinedAt,
            };
            _context.TeamMembers.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TeamMember> UpdateAsync(Guid id, UpdateTeamMemberDto dto)
        {
            var entity = await _context.TeamMembers.FindAsync(id);
            if (entity == null) return null;

            entity.TeamId = dto.TeamId;
            entity.PlayerId = dto.PlayerId;
            entity.Role = dto.Role;
            entity.JerseyNumber = dto.JerseyNumber;
            entity.JoinedAt = dto.JoinedAt;

            _context.TeamMembers.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.TeamMembers.FindAsync(id);
            if (entity == null) return false;
            _context.TeamMembers.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
