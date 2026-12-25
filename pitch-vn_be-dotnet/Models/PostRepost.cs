using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    /// <summary>User đã đăng lại bài viết; mỗi người đăng lại một bài tối đa một lần.</summary>
    [Table("post_reposts")]
    public class PostRepost
    {
        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
