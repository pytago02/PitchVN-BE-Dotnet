using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;

namespace pitch_vn_be_dotnet.Services.FollowService
{
    public class FollowService : IFollowService
    {
        private readonly AppDbContext _context;

        public FollowService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Guid>> GetFollowingIdsAsync(Guid followerId)
        {
            return await _context.UserFollows
                .Where(f => f.FollowerId == followerId)
                .Select(f => f.FollowedId)
                .ToListAsync();
        }

        public async Task<int?> SetFollowingAsync(Guid followerId, Guid followedId, bool following)
        {
            if (!await _context.Users.AnyAsync(u => u.Id == followedId && u.IsDeleted != true)) return null;

            await using var transaction = await _context.Database.BeginTransactionAsync();

            // Chỉ đổi số đếm khi thật sự thêm/xoá được dòng, nên bấm lặp lại không làm sai số
            var changed = following
                ? await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"INSERT INTO user_follows (follower_id, followed_id, created_at) VALUES ({followerId}, {followedId}, {DateTime.UtcNow}) ON CONFLICT DO NOTHING")
                : await _context.UserFollows
                    .Where(f => f.FollowerId == followerId && f.FollowedId == followedId)
                    .ExecuteDeleteAsync();

            if (changed > 0)
            {
                var delta = following ? 1 : -1;
                await _context.PlayerProfiles.Where(p => p.UserId == followedId)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.FollowersCount, p => Math.Max(0, (p.FollowersCount ?? 0) + delta)));
                await _context.PlayerProfiles.Where(p => p.UserId == followerId)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.FollowingCount, p => Math.Max(0, (p.FollowingCount ?? 0) + delta)));
            }

            await transaction.CommitAsync();

            return await _context.PlayerProfiles
                .Where(p => p.UserId == followedId)
                .Select(p => p.FollowersCount)
                .FirstOrDefaultAsync() ?? 0;
        }
    }
}
