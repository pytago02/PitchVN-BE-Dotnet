using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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

        private Viewer CurrentViewer => Viewer.From(User);

        private async Task<bool> CanView(Guid postId) => await _service.GetByIdAsync(postId, CurrentViewer) != null;

        private bool CanModify(Guid? ownerId)
        {
            return User.IsInRole("admin") || (ownerId != null && ownerId == GetCurrentUserId());
        }

        /// <summary>Bài viết phải có nội dung hoặc ảnh, trừ bài trích dẫn.</summary>
        private static bool IsEmptyPost(string? content, string? images, Guid? quotedPostId)
        {
            return string.IsNullOrWhiteSpace(content)
                   && (string.IsNullOrWhiteSpace(images) || images.Trim() == "[]")
                   && quotedPostId == null;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync(CurrentViewer));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _service.GetByIdAsync(id, CurrentViewer);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePostDto dto)
        {
            // Tác giả luôn là người đang đăng nhập, không lấy từ body
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();
            if (IsEmptyPost(dto.Content, dto.Images, dto.QuotedPostId))
                return BadRequest(new { message = "Bài viết không được để trống." });
            if (dto.Visibility != null && !PostVisibility.IsValid(dto.Visibility))
                return BadRequest(new { message = "Chế độ hiển thị không hợp lệ." });
            if (dto.QuotedPostId != null && !await CanView(dto.QuotedPostId.Value))
                return NotFound(new { message = "Bài viết được trích dẫn không còn tồn tại." });

            var entity = await _service.CreateAsync(dto, userId.Value);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostDto dto)
        {
            var post = await _service.GetByIdAsync(id, CurrentViewer);
            if (post == null) return NotFound();
            if (!CanModify(post.AuthorId)) return Forbid();

            if (IsEmptyPost(dto.Content ?? post.Content, dto.Images ?? post.Images, post.QuotedPostId))
                return BadRequest(new { message = "Bài viết không được để trống." });

            if (dto.Visibility != null && !PostVisibility.IsValid(dto.Visibility))
                return BadRequest(new { message = "Chế độ hiển thị không hợp lệ." });

            var entity = await _service.UpdateAsync(id, dto, GetCurrentUserId());
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var post = await _service.GetByIdAsync(id, CurrentViewer);
            if (post == null) return NotFound();
            if (!CanModify(post.AuthorId)) return Forbid();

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

            if (!await CanView(id)) return NotFound(new { message = "Post not found" });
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
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { message = "Vui lòng đăng nhập để bình luận." });
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { message = "Nội dung bình luận không được để trống." });

            if (!await CanView(id)) return NotFound(new { message = "Post not found" });
            var result = await _service.CommentPostAsync(id, dto.Content, userId.Value, dto.ReplyToId);
            if (!result) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Comment added successfully" });
        }

        // ── Repost / Share ─────────────────────────────────────

        /// <summary>Ai đã đăng lại bài nào, mới nhất trước.</summary>
        [HttpGet("reposts")]
        public async Task<IActionResult> GetReposts()
        {
            return Ok(await _service.GetRepostsAsync(CurrentViewer));
        }

        [Authorize]
        [HttpPost("{id}/repost")]
        public Task<IActionResult> Repost(Guid id) => SetReposted(id, true);

        [Authorize]
        [HttpDelete("{id}/repost")]
        public Task<IActionResult> UndoRepost(Guid id) => SetReposted(id, false);

        private async Task<IActionResult> SetReposted(Guid id, bool reposted)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            // Bỏ đăng lại thì luôn được, kể cả khi không còn quyền xem bài
            if (reposted && !await CanView(id)) return NotFound(new { message = "Không tìm thấy bài viết." });
            var repostsCount = await _service.SetRepostedAsync(id, userId.Value, reposted);
            if (repostsCount == null) return NotFound(new { message = "Không tìm thấy bài viết." });
            return Ok(new { isReposted = reposted, repostsCount });
        }

        [HttpPost("{id}/share")]
        public async Task<IActionResult> Share(Guid id)
        {
            if (!await CanView(id)) return NotFound(new { message = "Post not found" });
            var result = await _service.ShareAsync(id);
            if (!result) return NotFound(new { message = "Post not found" });
            return Ok(new { message = "Post shared successfully" });
        }
    }
}
