using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Services.PlayerProfileService;
using pitch_vn_be_dotnet.DTOs.PlayerProfile;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PlayerProfilesController : ControllerBase
    {
        private readonly IPlayerProfileService _service;
        private readonly AppDbContext _context;

        public PlayerProfilesController(IPlayerProfileService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var entity = await _service.GetByUserIdAsync(userId);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlayerProfileDto dto)
        {
            // Kiểm tra userId có tồn tại trong bảng users không
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại." });

            var entity = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlayerProfileDto dto)
        {
            var entity = await _service.UpdateAsync(id, dto);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
