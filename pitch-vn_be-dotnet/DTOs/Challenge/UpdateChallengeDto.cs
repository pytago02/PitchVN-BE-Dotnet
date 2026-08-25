using System;

namespace pitch_vn_be_dotnet.DTOs.Challenge
{
    public class UpdateChallengeDto
    {
        public Guid? PitchTypeId { get; set; }
        public Guid? ChallengeIndividualSubtypeId { get; set; }
        public Guid? CreatorTeamId { get; set; }
        public Guid? CreatorUserId { get; set; }
        public Guid? ChallengeFeeSplitId { get; set; }
        public Guid? ChallengeFormatId { get; set; }
        public DateTime? MatchDate { get; set; }
        public Guid? ChallengeTypeId { get; set; }
        public string? Title { get; set; }
        public string? MatchTime { get; set; }
        public string? PitchName { get; set; }
        public string? PitchAddress { get; set; }
        public string? District { get; set; }
        public int? EstimatedPrice { get; set; }
        
        public int? NeededSlots { get; set; }
        
        public string? Note { get; set; }
        public bool? HasPitchAlready { get; set; }
        public string? Status { get; set; }
        public int? ApplicantsCount { get; set; }
    }
}
