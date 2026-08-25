using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("time_slots")]
    public class TimeSlot
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("sub_pitch_id")]
        public Guid? SubPitchId { get; set; }

        [Column("date")]
        public DateTime? Date { get; set; }

        [Column("start_time")]
        public DateTime? StartTime { get; set; }

        [Column("end_time")]
        public DateTime? EndTime { get; set; }

        [Column("price")]
        public int? Price { get; set; }

        [Column("is_golden_hour")]
        public bool? IsGoldenHour { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
