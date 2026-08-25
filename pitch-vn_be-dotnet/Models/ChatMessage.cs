using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("chat_messages")]
    public class ChatMessage
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("conversation_id")]
        public Guid? ConversationId { get; set; }

        [Column("sender_id")]
        public Guid? SenderId { get; set; }

        [Column("sender_type")]
        public string? SenderType { get; set; }

        [Column("text")]
        public string? Text { get; set; }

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
