using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GamificationController : ControllerBase
    {
        private readonly IBadgeRepository _badgeRepository;
        private readonly ILeaderboardRepository _leaderboardRepository;
        private readonly IUserRepository _userRepository;

        public GamificationController(
            IBadgeRepository badgeRepository,
            ILeaderboardRepository leaderboardRepository,
            IUserRepository userRepository)
        {
            _badgeRepository = badgeRepository;
            _leaderboardRepository = leaderboardRepository;
            _userRepository = userRepository;
        }

        [HttpGet("badges/{userId}")]
        public async Task<IActionResult> GetUserBadges(int userId)
        {
            var badges = await _badgeRepository.GetUserBadgesAsync(userId);
            var response = badges.Select(b => new
            {
                userId = b.UserId,
                badgeName = b.BadgeName,
                description = b.Description,
                earnedAt = b.EarnedAt
            });

            return Ok(response);
        }

        [HttpGet("leaderboard/{classId}")]
        public async Task<IActionResult> GetClassLeaderboard(int classId)
        {
            var leaderboard = await _leaderboardRepository.GetClassLeaderboardAsync(classId);
            var users = await _userRepository.GetByIdsAsync(leaderboard.Select(l => l.UserId));
            
            var userDict = users.ToDictionary(u => u.Id);
            var response = leaderboard.Select((l, index) => new
            {
                userId = l.UserId,
                username = userDict.GetValueOrDefault(l.UserId)?.Username ?? "Unknown",
                score = l.Score,
                rank = index + 1
            });

            return Ok(response);
        }
    }
}