using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("player_positions")]
    public class PlayerPosition
    {
        [Column("player_profile_id")]
        public Guid PlayerProfileId { get; set; }
        
        [Column("position_id")]
        public Guid PositionId { get; set; }
    }
}
