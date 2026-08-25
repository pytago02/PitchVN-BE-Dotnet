using System;

namespace pitch_vn_be_dotnet.DTOs.ChatMessage
{
    public class UpdateChatMessageDto
    {
        public Guid? ConversationId { get; set; }
        public Guid? SenderId { get; set; }
        public string? SenderType { get; set; }
        public string? Text { get; set; }
    }
}
