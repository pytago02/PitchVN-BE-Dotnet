using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("post_interactions")]
    public class PostInteraction
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("post_id")]
        public Guid? PostId { get; set; }

        [Column("user_id")]
        public Guid? UserId { get; set; }

        [Column("content")]
        public string? Content { get; set; }

        [Column("reply_to_id")]
        public Guid? ReplyToId { get; set; }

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
