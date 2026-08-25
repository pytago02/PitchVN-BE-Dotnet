using System;
using System.ComponentModel.DataAnnotations;

namespace pitch_vn_be_dotnet.DTOs.MasterData
{
    public class MasterDataDto
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}
