using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("challenges")]
    public class Challenge
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("challenge_type_id")]
        public Guid ChallengeTypeId { get; set; }

        [Column("challenge_individual_subtype_id")]
        public Guid? ChallengeIndividualSubtypeId { get; set; }

        [Column("creator_team_id")]
        public Guid? CreatorTeamId { get; set; }

        [Column("creator_user_id")]
        public Guid? CreatorUserId { get; set; }

        [Column("title")]
        public string? Title { get; set; }

        [Column("challenge_format_id")]
        public Guid ChallengeFormatId { get; set; }

        [Column("match_date")]
        public DateTime? MatchDate { get; set; }

        [Column("match_time")]
        public string? MatchTime { get; set; }

        [Column("pitch_name")]
        public string? PitchName { get; set; }

        [Column("pitch_address")]
        public string? PitchAddress { get; set; }

        [Column("district")]
        public string? District { get; set; }

        [Column("challenge_fee_split_id")]
        public Guid? ChallengeFeeSplitId { get; set; }

        [Column("estimated_price")]
        public int? EstimatedPrice { get; set; }

        [Column("needed_slots")]
        public int? NeededSlots { get; set; }

        [Column("note")]
        public string? Note { get; set; }

        [Column("has_pitch_already")]
        public bool? HasPitchAlready { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("applicants_count")]
        public int? ApplicantsCount { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
