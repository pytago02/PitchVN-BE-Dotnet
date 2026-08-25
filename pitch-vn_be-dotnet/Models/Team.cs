using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("teams")]
    public class Team
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("captain_id")]
        public Guid? CaptainId { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("logo")]
        public string? Logo { get; set; }

        [Column("district")]
        public string? District { get; set; }

        [Column("city")]
        public string? City { get; set; }

        [Column("home_pitch")]
        public string? HomePitch { get; set; }

        [Column("main_kit_color")]
        public string? MainKitColor { get; set; }

        [Column("sub_kit_color")]
        public string? SubKitColor { get; set; }

        [Column("rank_id")]
        public Guid? RankId { get; set; }

        [Column("elo_score")]
        public int? EloScore { get; set; }

        [Column("total_matches")]
        public int? TotalMatches { get; set; }

        [Column("wins")]
        public int? Wins { get; set; }

        [Column("draws")]
        public int? Draws { get; set; }

        [Column("losses")]
        public int? Losses { get; set; }

        [Column("fair_play_rating")]
        public double? FairPlayRating { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
