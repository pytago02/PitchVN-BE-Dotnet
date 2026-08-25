using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("tournaments")]
    public class Tournament
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("tournament_format_id")]
        public Guid? TournamentFormatId { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("min_rank")]
        public string? MinRank { get; set; }

        [Column("fee")]
        public int? Fee { get; set; }

        [Column("prize")]
        public string? Prize { get; set; }

        [Column("location")]
        public string? Location { get; set; }

        [Column("start_date")]
        public DateTime? StartDate { get; set; }

        [Column("end_date")]
        public DateTime? EndDate { get; set; }

        [Column("organizer_id")]
        public Guid? OrganizerId { get; set; }

        [Column("max_teams")]
        public int? MaxTeams { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
