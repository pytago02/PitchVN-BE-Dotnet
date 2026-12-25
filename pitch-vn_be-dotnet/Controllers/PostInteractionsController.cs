using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Services.PostInteractionService;
using pitch_vn_be_dotnet.Services.PostService;
using pitch_vn_be_dotnet.DTOs.PostInteraction;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PostInteractionsController : ControllerBase
    {
        private readonly IPostInteractionService _service;

        public PostInteractionsController(IPostInteractionService service)
        {
            _service = service;
        }

        private Guid? GetCurrentUserId()
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(sub, out var userId) ? userId : null;
        }

        private bool CanModify(Guid? ownerId)
        {
            return User.IsInRole("admin") || (ownerId != null && ownerId == GetCurrentUserId());
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync(Viewer.From(User)));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _service.GetByIdAsync(id, Viewer.From(User));
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePostInteractionDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();
            dto.UserId = userId;

            var entity = await _service.CreateAsync(dto, Viewer.From(User));
            if (entity == null) return NotFound(new { message = "Không tìm thấy bài viết." });
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostInteractionDto dto)
        {
            var interaction = await _service.GetByIdAsync(id, Viewer.From(User));
            if (interaction == null || interaction.IsDeleted == true) return NotFound();
            if (!CanModify(interaction.UserId)) return Forbid();
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { message = "Nội dung bình luận không được để trống." });

            var entity = await _service.UpdateContentAsync(id, dto.Content, GetCurrentUserId());
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var interaction = await _service.GetByIdAsync(id, Viewer.From(User));
            if (interaction == null || interaction.IsDeleted == true) return NotFound();
            // Chủ bài viết được xoá (không được sửa) bình luận của người khác trong bài mình
            if (!CanModify(interaction.UserId) && !CanModify(await _service.GetPostAuthorIdAsync(id))) return Forbid();

            var result = await _service.DeleteAsync(id, GetCurrentUserId());
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
