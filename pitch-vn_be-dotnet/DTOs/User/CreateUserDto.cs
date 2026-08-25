using System;

namespace pitch_vn_be_dotnet.DTOs.User
{
    public class CreateUserDto
    {
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
    }
}
