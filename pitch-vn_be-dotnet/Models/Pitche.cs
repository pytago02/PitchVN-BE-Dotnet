using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models
{
    [Table("pitches")]
    public class Pitche
    {
        [Column("id")]
        [Key]
        public Guid Id { get; set; }

        [Column("owner_id")]
        public Guid? OwnerId { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("district")]
        public string? District { get; set; }

        [Column("city")]
        public string? City { get; set; }

        [Column("lat")]
        public double? Lat { get; set; }

        [Column("lng")]
        public double? Lng { get; set; }

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("cover_image")]
        public string? CoverImage { get; set; }

        [Column("images")]
        public string? Images { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("open_hours")]
        public string? OpenHours { get; set; }

        [Column("facilities")]
        public List<Guid> Facilities { get; set; } = new();

        [Column("rating")]
        public double? Rating { get; set; }

        [Column("review_count")]
        public int? ReviewCount { get; set; }

        [Column("min_price")]
        public int? MinPrice { get; set; }

        [Column("max_price")]
        public int? MaxPrice { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

    }
}
