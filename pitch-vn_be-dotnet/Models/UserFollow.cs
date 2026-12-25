using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    /// <summary>FollowerId đang theo dõi FollowedId (cả hai là id trong bảng users).</summary>
    [Table("user_follows")]
    public class UserFollow
    {
        [Column("follower_id")]
        public Guid FollowerId { get; set; }

        [Column("followed_id")]
        public Guid FollowedId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
