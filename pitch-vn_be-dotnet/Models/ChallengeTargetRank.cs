using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("challenge_target_ranks")]
    public class ChallengeTargetRank
    {
        [Column("challenge_id")]
        public Guid ChallengeId { get; set; }
        
        [Column("rank_id")]
        public Guid RankId { get; set; }
    }
}
