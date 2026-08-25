using System;

namespace pitch_vn_be_dotnet.DTOs.TournamentMatche
{
    public class UpdateTournamentMatcheDto
    {
        public Guid? TournamentId { get; set; }
        public Guid? TeamAId { get; set; }
        public Guid? TeamBId { get; set; }
        public string? Stage { get; set; }
        public string? RoundName { get; set; }
        public int? ScoreA { get; set; }
        public int? ScoreB { get; set; }
        public string? Status { get; set; }
        public DateTime? MatchTime { get; set; }
        public string? PitchName { get; set; }
    }
}
