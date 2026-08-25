using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TeamMember;

namespace pitch_vn_be_dotnet.Services.TeamMemberService
{
    public interface ITeamMemberService
    {
        Task<IEnumerable<TeamMember>> GetAllAsync();
        Task<TeamMember> GetByIdAsync(Guid id);
        Task<TeamMember> CreateAsync(CreateTeamMemberDto dto);
        Task<TeamMember> UpdateAsync(Guid id, UpdateTeamMemberDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
