using System;

namespace pitch_vn_be_dotnet.DTOs.TimeSlot
{
    public class CreateTimeSlotDto
    {
        public Guid? SubPitchId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? Price { get; set; }
        public bool? IsGoldenHour { get; set; }
        public string? Status { get; set; }
    }
}
