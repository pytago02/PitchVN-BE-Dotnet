using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Services.PostService;
using pitch_vn_be_dotnet.DTOs.Post;
using pitch_vn_be_dotnet.DTOs.PostInteraction;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _service;

        public PostsController(IPostService service)
        {
            _service = service;
        }

        private Guid? GetCurrentUserId()
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.FindFirstValue("sub");
            if (Guid.TryParse(sub, out var userId))
                return userId;
            return null;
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePostDto dto)
        {
            var entity = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostDto dto)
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

        // ── Like / Unlike ──────────────────────────────────────

        [HttpPost("{id}/like")]
        public async Task<IActionResult> Like(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { message = "Vui lòng đăng nhập để thích bài viết." });

            var (success, isLiked) = await _service.LikePostAsync(id, userId.Value);
            if (!success) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Post liked successfully", isLiked });
        }

        [HttpPost("{id}/unlike")]
        public async Task<IActionResult> Unlike(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { message = "Vui lòng đăng nhập để bỏ thích." });

            var (success, isLiked) = await _service.UnlikePostAsync(id, userId.Value);
            if (!success) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Post unliked successfully", isLiked });
        }

        [HttpGet("{id}/liked")]
        public async Task<IActionResult> IsLiked(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Ok(new { isLiked = false });

            var liked = await _service.HasUserLikedAsync(id, userId.Value);
            return Ok(new { isLiked = liked });
        }

        // ── Comment ────────────────────────────────────────────

        [HttpPost("{id}/comment")]
        public async Task<IActionResult> Comment(Guid id, [FromBody] CreatePostInteractionDto dto)
        {
            // Prefer userId from JWT, fallback to body for backward compat
            var userId = GetCurrentUserId() ?? dto.UserId;
            if (userId == null || string.IsNullOrWhiteSpace(dto.Content))
            {
                return BadRequest(new { message = "UserId and Content are required" });
            }

            var result = await _service.CommentPostAsync(id, dto.Content, userId.Value, dto.ReplyToId);
            if (!result) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Comment added successfully" });
        }

        // ── Repost / Share ─────────────────────────────────────

        [HttpPost("{id}/repost")]
        public async Task<IActionResult> Repost(Guid id)
        {
            var result = await _service.RepostAsync(id);
            if (!result) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Post reposted successfully" });
        }

        [HttpPost("{id}/share")]
        public async Task<IActionResult> Share(Guid id)
        {
            var result = await _service.ShareAsync(id);
            if (!result) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Post shared successfully" });
        }
    }
}
