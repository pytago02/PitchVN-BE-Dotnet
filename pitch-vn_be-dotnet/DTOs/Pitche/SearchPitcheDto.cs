using System;
using System.ComponentModel.DataAnnotations;

namespace pitch_vn_be_dotnet.DTOs.Pitche
{
    public class SearchPitcheDto
    {
        // Radius filter
        public double? Lat { get; set; }
        public double? Lng { get; set; }
        public double? Radius { get; set; } // in kilometers

        // Location filter
        public string? City { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; } // Will search within Address

        // Time filter
        public DateTime? Date { get; set; } // Filter pitches that have available slots on this date
        public TimeSpan? StartTime { get; set; } // Optional: specific start time
        public TimeSpan? EndTime { get; set; } // Optional: specific end time

        // Utilities filter
        public string? Facilities { get; set; } // Comma separated list of facilities, e.g. "wifi,parking"
    }
}
