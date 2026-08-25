using System;

namespace pitch_vn_be_dotnet.DTOs.PostInteraction
{
    public class CreatePostInteractionDto
    {
        public Guid? PostId { get; set; }
        public Guid? UserId { get; set; }
        public string? Content { get; set; }
        public Guid? ReplyToId { get; set; }
    }
}
