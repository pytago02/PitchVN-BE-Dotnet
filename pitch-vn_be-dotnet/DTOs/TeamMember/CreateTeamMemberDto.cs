using System;

namespace pitch_vn_be_dotnet.DTOs.TeamMember
{
    public class CreateTeamMemberDto
    {
        public Guid? TeamId { get; set; }
        public Guid? PlayerId { get; set; }
        public string? Role { get; set; }
        public int? JerseyNumber { get; set; }
        public DateTime? JoinedAt { get; set; }
    }
}
