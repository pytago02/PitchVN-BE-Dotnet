using System.ComponentModel.DataAnnotations;

namespace pitch_vn_be_dotnet.DTOs.User
{
    public class CreateUserDto
    {
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = null!;
    }
}
