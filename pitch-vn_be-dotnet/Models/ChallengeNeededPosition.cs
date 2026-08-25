using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("challenge_needed_positions")]
    public class ChallengeNeededPosition
    {
        [Column("challenge_id")]
        public Guid ChallengeId { get; set; }
        
        [Column("position_id")]
        public Guid PositionId { get; set; }
    }
}
