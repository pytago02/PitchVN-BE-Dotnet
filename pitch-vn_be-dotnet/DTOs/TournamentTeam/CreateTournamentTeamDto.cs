using System;

namespace pitch_vn_be_dotnet.DTOs.TournamentTeam
{
    public class CreateTournamentTeamDto
    {
        public Guid? TournamentId { get; set; }
        public Guid? TeamId { get; set; }
        public string? GroupName { get; set; }
    }
}
