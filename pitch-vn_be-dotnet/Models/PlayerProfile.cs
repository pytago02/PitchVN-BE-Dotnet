using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("player_profiles")]
    public class PlayerProfile
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid? UserId { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("avatar")]
        public string? Avatar { get; set; }

        [Column("cover_photo")]
        public string? CoverPhoto { get; set; }

        [Column("bio")]
        public string? Bio { get; set; }

        [Column("foot_id")]
        public Guid? FootId { get; set; }

        [Column("rank_id")]
        public Guid? RankId { get; set; }

        [Column("province_id")]
        public string? ProvinceId { get; set; }

        [Column("district_id")]
        public string? DistrictId { get; set; }

        [Column("ward_id")]
        public string? WardId { get; set; }

        [Column("elo_score")]
        public int? EloScore { get; set; }

        [Column("matches_played")]
        public int? MatchesPlayed { get; set; }

        [Column("matches_won")]
        public int? MatchesWon { get; set; }

        [Column("followers_count")]
        public int? FollowersCount { get; set; }

        [Column("following_count")]
        public int? FollowingCount { get; set; }

        [Column("social_links", TypeName = "jsonb")]
        public System.Text.Json.JsonDocument? SocialLinks { get; set; }

        [Column("is_private")]
        public bool? IsPrivate { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
