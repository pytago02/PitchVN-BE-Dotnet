using System;

namespace pitch_vn_be_dotnet.DTOs.SubPitche
{
    public class UpdateSubPitcheDto
    {
        public Guid? PitchId { get; set; }
        public string? Name { get; set; }
        public Guid? PitchTypeId { get; set; }
        public string? Surface { get; set; }
        public int? BasePrice { get; set; }
        public bool? HasCover { get; set; }
    }
}

