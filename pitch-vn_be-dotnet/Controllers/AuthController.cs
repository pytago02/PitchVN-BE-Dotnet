using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace pitch_vn_be_dotnet.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public class RegisterRequest
        {
            public string Username { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        public class LoginRequest
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
        
        public class FbLoginRequest
        {
            public string Token { get; set; } = string.Empty;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var usernameExists = await _context.Users.AnyAsync(u => u.Username == request.Username);
            var emailExists = await _context.Users.AnyAsync(u => u.Email == request.Email);

            if (usernameExists && emailExists)
            {
                return BadRequest(new { message = "Tên đăng nhập và Email đều đã tồn tại." });
            }
            else if (usernameExists)
            {
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại." });
            }
            else if (emailExists)
            {
                return BadRequest(new { message = "Email đã được sử dụng." });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                Role = "player",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var sql = @"
                INSERT INTO users (id, username, password_hash, email, phone, role, created_at, is_deleted) 
                VALUES (@p0, @p1, @p2, @p3, @p4, @p5::user_role, @p6, @p7)";
            
            await _context.Database.ExecuteSqlRawAsync(sql, 
                user.Id, user.Username, user.PasswordHash, user.Email, user.Phone, user.Role, user.CreatedAt, user.IsDeleted);

            return Ok(new { message = "Đăng ký thành công." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username || u.Email == request.Username);
            
            if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            {
                return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác." });
            }

            bool isPasswordValid = false;
            try 
            {
                // Try to verify with BCrypt
                isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            } 
            catch (BCrypt.Net.SaltParseException) 
            {
                // Fallback for unhashed seeded passwords
                isPasswordValid = (request.Password == user.PasswordHash);
                
                // Optional: Update to hashed password here so it works next time
                if (isPasswordValid) 
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                    await _context.SaveChangesAsync();
                }
            }

            if (!isPasswordValid)
            {
                return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác." });
            }

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token = token,
                user = new
                {
                    id = user.Id,
                    role = user.Role,
                    name = user.Username,
                    avatar = "https://i.pravatar.cc/150"
                }
            });
        }
        
        [HttpPost("login-facebook")]
        public IActionResult LoginFacebook([FromBody] FbLoginRequest request)
        {
            // Mock Facebook verification
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "fb_user",
                Role = "player"
            };
            var token = GenerateJwtToken(user);
            return Ok(new
            {
                token = token,
                user = new
                {
                    id = user.Id,
                    role = user.Role,
                    name = "Facebook User",
                    avatar = "https://i.pravatar.cc/150"
                }
            });
        }

        private string GenerateJwtToken(User user)
        {
            // Get secret from config or use fallback
            var secretKey = _configuration["Jwt:Key"] ?? "super_secret_key_pitchvn_1234567890123456";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username ?? ""),
                new Claim(ClaimTypes.Role, user.Role ?? "player"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "PitchVN",
                audience: _configuration["Jwt:Audience"] ?? "PitchVN_Client",
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
