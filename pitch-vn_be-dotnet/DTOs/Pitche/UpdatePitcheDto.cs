using System;

namespace pitch_vn_be_dotnet.DTOs.Pitche
{
    public class UpdatePitcheDto
    {
        public Guid? OwnerId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public double? Lat { get; set; }
        public double? Lng { get; set; }
        public string? Phone { get; set; }
        public string? CoverImage { get; set; }
        public string? Images { get; set; }
        public string? Description { get; set; }
        public string? OpenHours { get; set; }
        public List<Guid>? Facilities { get; set; }
        public double? Rating { get; set; }
        public int? ReviewCount { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
    }
}
