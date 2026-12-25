using System;
using System.Linq;
using System.Security.Claims;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;

namespace pitch_vn_be_dotnet.Services.PostService
{
    /// <summary>Người đang xem; UserId null là khách chưa đăng nhập.</summary>
    public record Viewer(Guid? UserId, bool IsAdmin)
    {
        public static Viewer From(ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
            return new Viewer(Guid.TryParse(sub, out var id) ? id : null, user.IsInRole("admin"));
        }
    }

    /// <summary>Ai được xem bài viết. Mọi nơi trả bài viết hoặc bình luận ra ngoài đều phải lọc qua VisiblePosts.</summary>
    public static class PostVisibility
    {
        public const string Public = "public";
        public const string Followers = "followers";
        /// <summary>Bạn bè: hai người theo dõi lẫn nhau.</summary>
        public const string Friends = "friends";

        public static bool IsValid(string value) => value is Public or Followers or Friends;

        public static IQueryable<Post> VisiblePosts(this AppDbContext context, Viewer viewer)
        {
            if (viewer.IsAdmin) return context.Posts;
            if (viewer.UserId is not Guid me) return context.Posts.Where(p => p.Visibility == Public);

            return context.Posts.Where(p =>
                p.Visibility == Public
                || p.AuthorId == me
                || (context.UserFollows.Any(f => f.FollowerId == me && f.FollowedId == p.AuthorId)
                    && (p.Visibility == Followers
                        || context.UserFollows.Any(f => f.FollowerId == p.AuthorId && f.FollowedId == me))));
        }
    }
}
