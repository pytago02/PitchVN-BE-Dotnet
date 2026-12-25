using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace pitch_vn_be_dotnet.Services.FollowService
{
    public interface IFollowService
    {
        /// <summary>Id các user mà followerId đang theo dõi.</summary>
        Task<List<Guid>> GetFollowingIdsAsync(Guid followerId);

        /// <summary>Theo dõi hoặc bỏ theo dõi. Trả về số người theo dõi mới, null nếu user không tồn tại.</summary>
        Task<int?> SetFollowingAsync(Guid followerId, Guid followedId, bool following);
    }
}
