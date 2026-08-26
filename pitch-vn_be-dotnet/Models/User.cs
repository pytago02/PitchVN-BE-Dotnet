using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("users")]
    public class User
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("username")]
        public string? Username { get; set; }

        [Column("password_hash")]
        [System.Text.Json.Serialization.JsonIgnore]
        public string? PasswordHash { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("role", TypeName = "user_role")]
        public string? Role { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

        [Column("facebook_id")]
        public string? FacebookId { get; set; }

    }
}

