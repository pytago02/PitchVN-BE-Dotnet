namespace pitch_vn_be_dotnet.DTOs.PostInteraction
{
    /// <summary>Chỉ sửa được nội dung; người viết, bài viết và bình luận được trả lời không đổi.</summary>
    public class UpdatePostInteractionDto
    {
        public string? Content { get; set; }
    }
}
