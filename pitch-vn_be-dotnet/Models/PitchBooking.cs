using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("pitch_bookings")]
    public class PitchBooking
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("booking_code")]
        public string? BookingCode { get; set; }

        [Column("pitch_id")]
        public Guid? PitchId { get; set; }

        [Column("sub_pitch_id")]
        public Guid? SubPitchId { get; set; }

        [Column("time_slot_id")]
        public Guid? TimeSlotId { get; set; }

        [Column("user_id")]
        public Guid? UserId { get; set; }

        [Column("user_name")]
        public string? UserName { get; set; }

        [Column("user_phone")]
        public string? UserPhone { get; set; }

        [Column("user_note")]
        public string? UserNote { get; set; }

        [Column("total_price")]
        public int? TotalPrice { get; set; }

        [Column("payment_method_id")]
        public Guid? PaymentMethodId { get; set; }

        [Column("payment_status")]
        public string? PaymentStatus { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
