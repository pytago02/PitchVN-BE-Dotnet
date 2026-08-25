using System;

namespace pitch_vn_be_dotnet.DTOs.PitchBooking
{
    public class CreatePitchBookingDto
    {
        public string? BookingCode { get; set; }
        public Guid? PitchId { get; set; }
        public Guid? SubPitchId { get; set; }
        public Guid? TimeSlotId { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserPhone { get; set; }
        public string? UserNote { get; set; }
        public int? TotalPrice { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentStatus { get; set; }
    }
}

