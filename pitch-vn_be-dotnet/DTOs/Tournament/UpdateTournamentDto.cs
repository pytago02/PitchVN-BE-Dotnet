using System;

namespace pitch_vn_be_dotnet.DTOs.Tournament
{
    public class UpdateTournamentDto
    {
        public string? Name { get; set; }
        public Guid? TournamentFormatId { get; set; }
        public string? Status { get; set; }
        public string? MinRank { get; set; }
        public int? Fee { get; set; }
        public string? Prize { get; set; }
        public string? Location { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? OrganizerId { get; set; }
        public int? MaxTeams { get; set; }
    }
}

