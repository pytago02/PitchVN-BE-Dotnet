using System;

namespace pitch_vn_be_dotnet.DTOs.Team
{
    public class CreateTeamDto
    {
        public Guid? CaptainId { get; set; }
        public string? Name { get; set; }
        public string? Logo { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public string? HomePitch { get; set; }
        public string? MainKitColor { get; set; }
        public string? SubKitColor { get; set; }
        public Guid? RankId { get; set; }
        public int? EloScore { get; set; }
        public int? TotalMatches { get; set; }
        public int? Wins { get; set; }
        public int? Draws { get; set; }
        public int? Losses { get; set; }
        public double? FairPlayRating { get; set; }
        public string? Description { get; set; }
    }
}

