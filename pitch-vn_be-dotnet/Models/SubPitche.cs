using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("sub_pitches")]
    public class SubPitche
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("pitch_id")]
        public Guid? PitchId { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("pitch_type_id")]
        public Guid PitchTypeId { get; set; }

        [Column("surface")]
        public string? Surface { get; set; }

        [Column("base_price")]
        public int? BasePrice { get; set; }

        [Column("has_cover")]
        public bool? HasCover { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
