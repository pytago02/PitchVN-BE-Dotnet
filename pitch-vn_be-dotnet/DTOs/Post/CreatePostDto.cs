using System;

namespace pitch_vn_be_dotnet.DTOs.Post
{
    public class CreatePostDto
    {
        public Guid? AuthorId { get; set; }
        public string? AuthorType { get; set; }
        public Guid? PostTypeId { get; set; }
        public string? Content { get; set; }
        public string? Images { get; set; }
        /// <summary>public, followers hoặc friends.</summary>
        public string? Visibility { get; set; }
        public Guid? QuotedPostId { get; set; }
        public string? Location { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public double? ReachScore { get; set; }
        public int? LikesCount { get; set; }
        public int? CommentsCount { get; set; }
        public int? RepostsCount { get; set; }
        public int? SharesCount { get; set; }
    }
}

