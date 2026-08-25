using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("team_members")]
    public class TeamMember
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("team_id")]
        public Guid? TeamId { get; set; }

        [Column("player_id")]
        public Guid? PlayerId { get; set; }

        [Column("role")]
        public string? Role { get; set; }

        [Column("jersey_number")]
        public int? JerseyNumber { get; set; }

        [Column("joined_at")]
        public DateTime? JoinedAt { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
