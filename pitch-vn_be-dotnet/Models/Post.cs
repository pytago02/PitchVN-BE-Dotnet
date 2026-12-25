using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("posts")]
    public class Post
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("author_id")]
        public Guid? AuthorId { get; set; }

        [Column("author_type")]
        public string? AuthorType { get; set; }

        [Column("post_type_id")]
        public Guid? PostTypeId { get; set; }

        [Column("content")]
        public string? Content { get; set; }

        [Column("images")]
        public string? Images { get; set; }

        [Column("location")]
        public string? Location { get; set; }

        [Column("district")]
        public string? District { get; set; }

        [Column("city")]
        public string? City { get; set; }

        [Column("reach_score")]
        public double? ReachScore { get; set; }

        [Column("likes_count")]
        public int? LikesCount { get; set; }

        [Column("comments_count")]
        public int? CommentsCount { get; set; }

        [Column("reposts_count")]
        public int? RepostsCount { get; set; }

        [Column("shares_count")]
        public int? SharesCount { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

        /// <summary>Bài được trích dẫn. Vẫn giữ id khi bài đó đã bị xoá, để biết là từng có trích dẫn.</summary>
        [Column("quoted_post_id")]
        public Guid? QuotedPostId { get; set; }

        /// <summary>Ai được xem: public, followers hoặc friends (xem PostVisibility).</summary>
        [Column("visibility")]
        public string Visibility { get; set; } = "public";

    }
}
