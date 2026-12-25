using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Services.FollowService;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class FollowsController : ControllerBase
    {
        private readonly IFollowService _service;

        public FollowsController(IFollowService service)
        {
            _service = service;
        }

        /// <summary>Id các user mà người đang đăng nhập theo dõi.</summary>
        [HttpGet]
        public async Task<IActionResult> GetFollowing()
        {
            if (!TryGetCurrentUserId(out var userId)) return Unauthorized();
            return Ok(await _service.GetFollowingIdsAsync(userId));
        }

        [HttpPost("{followedId:guid}")]
        public Task<IActionResult> Follow(Guid followedId) => SetFollowing(followedId, true);

        [HttpDelete("{followedId:guid}")]
        public Task<IActionResult> Unfollow(Guid followedId) => SetFollowing(followedId, false);

        private async Task<IActionResult> SetFollowing(Guid followedId, bool following)
        {
            if (!TryGetCurrentUserId(out var userId)) return Unauthorized();
            if (userId == followedId) return BadRequest(new { message = "Bạn không thể tự theo dõi chính mình." });

            var followersCount = await _service.SetFollowingAsync(userId, followedId, following);
            if (followersCount == null) return NotFound(new { message = "Không tìm thấy người dùng." });
            return Ok(new { isFollowing = following, followersCount });
        }

        private bool TryGetCurrentUserId(out Guid userId) =>
            Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub"), out userId);
    }
}
