using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;
using OGLH.Api.Extensions;
using OGLH.Application.DTOs;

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
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IGeminiService _geminiService;

        public GamificationController(
            IBadgeRepository badgeRepository,
            ILeaderboardRepository leaderboardRepository,
            IUserRepository userRepository,
            IAssignmentRepository assignmentRepository,
            ILessonRepository lessonRepository,
            IEnrollmentRepository enrollmentRepository,
            IGeminiService geminiService)
        {
            _badgeRepository = badgeRepository;
            _leaderboardRepository = leaderboardRepository;
            _userRepository = userRepository;
            _assignmentRepository = assignmentRepository;
            _lessonRepository = lessonRepository;
            _enrollmentRepository = enrollmentRepository;
            _geminiService = geminiService;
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

        [HttpGet("leaderboard/my-class")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyClassLeaderboard()
        {
            var userId = this.GetCurrentUserIdOrThrow();
            var classIds = await _enrollmentRepository.GetClassesForStudentAsync(userId);
            
            if (!classIds.Any())
            {
                return Ok(new List<object>());
            }

            // For now, use the first class the student is enrolled in
            var primaryClassId = classIds.First();

            var leaderboard = await _leaderboardRepository.GetClassLeaderboardAsync(primaryClassId);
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

        [HttpPost("generate-game/{assignmentId}")]
        public async Task<IActionResult> GenerateGame(int assignmentId)
        {
            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null) return NotFound("Assignment not found.");

            var lesson = await _lessonRepository.GetByIdAsync(assignment.LessonId);
            if (lesson == null) return NotFound("Lesson not found.");

            // Construct text for AI
            var content = $@"Lesson Title: {lesson.Title}
Subject: {lesson.Subject}
Description: {lesson.Description}";

            var gameConfig = await _geminiService.GenerateGameConfigAsync(content, $"Assignment ID: {assignmentId}");
            
            if (string.IsNullOrEmpty(gameConfig))
            {
                return BadRequest("Failed to generate game configuration.");
            }

            assignment.GameConfig = gameConfig;
            await _assignmentRepository.UpdateAsync(assignment);
            await _assignmentRepository.SaveChangesAsync();

            return Ok(new { assignmentId, gameConfig = System.Text.Json.JsonSerializer.Deserialize<object>(gameConfig) });
        }

        [HttpPost("submit-score/{assignmentId}")]
        public async Task<IActionResult> SubmitScore(int assignmentId, [FromBody] int score)
        {
            var userId = this.GetCurrentUserIdOrThrow();
            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null) return NotFound("Assignment not found.");

            // Ensure enrollment
            var enrollment = await _enrollmentRepository.GetByStudentAndClassAsync(userId, assignment.ClassId);
            if (enrollment == null) return Forbid();

            // Record progress
            var status = await _assignmentRepository.GetStatusAsync(assignmentId, userId);
            if (status == null)
            {
                status = new AssignmentStatus
                {
                    AssignmentId = assignmentId,
                    StudentId = userId,
                    Status = "Completed",
                    Score = score,
                    CompletedAt = DateTime.UtcNow
                };
                await _assignmentRepository.AddAsync(status);
            }
            else
            {
                status.Status = "Completed";
                status.Score = Math.Max(status.Score ?? 0, score);
                status.CompletedAt = DateTime.UtcNow;
            }

            // Update leaderboard
            await _leaderboardRepository.AddOrUpdateScoreAsync(userId, assignment.ClassId, score);

            await _assignmentRepository.SaveChangesAsync();
            await _leaderboardRepository.SaveChangesAsync();

            return Ok(new { message = "Score recorded successfully!", score });
        }
    }
}