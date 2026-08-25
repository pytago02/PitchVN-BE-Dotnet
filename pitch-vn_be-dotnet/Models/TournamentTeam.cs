using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("tournament_teams")]
    public class TournamentTeam
    {
        [Column("tournament_id")]
        public Guid? TournamentId { get; set; }

        [Column("team_id")]
        public Guid? TeamId { get; set; }

        [Column("group_name")]
        public string? GroupName { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
