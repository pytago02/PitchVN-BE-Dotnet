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
        public async Task<IActionResult> LoginFacebook([FromBody] FbLoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Token))
                return BadRequest(new { message = "Token không hợp lệ." });

            // 1. Xác thực accessToken với Facebook Graph API
            string fbUserId;
            string fbName;
            string fbEmail;

            using var httpClient = new System.Net.Http.HttpClient();
            var fbApiUrl = $"https://graph.facebook.com/me?fields=id,name,email&access_token={Uri.EscapeDataString(request.Token)}";
            
            System.Net.Http.HttpResponseMessage fbResponse;
            try
            {
                fbResponse = await httpClient.GetAsync(fbApiUrl);
            }
            catch
            {
                return StatusCode(502, new { message = "Không thể kết nối đến Facebook." });
            }

            if (!fbResponse.IsSuccessStatusCode)
                return Unauthorized(new { message = "Token Facebook không hợp lệ hoặc đã hết hạn." });

            var fbJson = await fbResponse.Content.ReadAsStringAsync();
            var fbData = System.Text.Json.JsonDocument.Parse(fbJson).RootElement;

            if (!fbData.TryGetProperty("id", out var idProp))
                return Unauthorized(new { message = "Không thể lấy thông tin từ Facebook." });

            fbUserId = idProp.GetString() ?? "";
            fbName = fbData.TryGetProperty("name", out var nameProp) ? (nameProp.GetString() ?? "Facebook User") : "Facebook User";
            fbEmail = fbData.TryGetProperty("email", out var emailProp) ? (emailProp.GetString() ?? "") : "";

            // 2. Tìm user theo facebook_id
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.FacebookId == fbUserId);

            if (existingUser != null)
            {
                // User đã tồn tại → đăng nhập bình thường
                var existingToken = GenerateJwtToken(existingUser);
                return Ok(new
                {
                    token = existingToken,
                    user = new
                    {
                        id = existingUser.Id,
                        role = existingUser.Role,
                        name = existingUser.Username,
                        avatar = $"https://graph.facebook.com/{fbUserId}/picture?type=large",
                        facebookProfileUrl = $"https://www.facebook.com/{fbUserId}"
                    }
                });
            }

            // 3. Chưa có user → tạo mới trong DB
            var newUserId = Guid.NewGuid();
            var username = $"fb_{fbUserId}";

            var insertSql = @"
                INSERT INTO users (id, username, password_hash, email, phone, role, facebook_id, created_at, is_deleted)
                VALUES (@p0, @p1, @p2, @p3, @p4, @p5::user_role, @p6, @p7, @p8)";

            await _context.Database.ExecuteSqlRawAsync(insertSql,
                newUserId,
                username,
                "",           // password_hash trống vì đăng nhập bằng Facebook
                fbEmail,
                (object?)null,
                "player",
                fbUserId,
                DateTime.UtcNow,
                false);

            var newUser = new User
            {
                Id = newUserId,
                Username = fbName,
                Role = "player"
            };

            var newToken = GenerateJwtToken(newUser);
            return Ok(new
            {
                token = newToken,
                user = new
                {
                    id = newUserId,
                    role = "player",
                    name = fbName,
                    avatar = $"https://graph.facebook.com/{fbUserId}/picture?type=large",
                    facebookProfileUrl = $"https://www.facebook.com/{fbUserId}"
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
