using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("tournament_matches")]
    public class TournamentMatche
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("tournament_id")]
        public Guid? TournamentId { get; set; }

        [Column("team_a_id")]
        public Guid? TeamAId { get; set; }

        [Column("team_b_id")]
        public Guid? TeamBId { get; set; }

        [Column("stage")]
        public string? Stage { get; set; }

        [Column("round_name")]
        public string? RoundName { get; set; }

        [Column("score_a")]
        public int? ScoreA { get; set; }

        [Column("score_b")]
        public int? ScoreB { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("match_time")]
        public DateTime? MatchTime { get; set; }

        [Column("pitch_name")]
        public string? PitchName { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
