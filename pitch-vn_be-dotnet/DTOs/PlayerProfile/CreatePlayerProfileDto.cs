using System;

namespace pitch_vn_be_dotnet.DTOs.PlayerProfile
{
    public class CreatePlayerProfileDto
    {
        public Guid? UserId { get; set; }
        public string? Name { get; set; }
        public string? Avatar { get; set; }
        public string? CoverPhoto { get; set; }
        public string? Bio { get; set; }
        public System.Collections.Generic.List<Guid>? PositionIds { get; set; }
        public Guid? FootId { get; set; }
        public string? ProvinceId { get; set; }
        public string? DistrictId { get; set; }
        public string? WardId { get; set; }
        public Guid? RankId { get; set; }
        public int? EloScore { get; set; }
        public int? MatchesPlayed { get; set; }
        public int? MatchesWon { get; set; }
        public int? FollowersCount { get; set; }
        public int? FollowingCount { get; set; }
        public string? SocialLinks { get; set; }
        public bool? IsPrivate { get; set; }
    }
}

