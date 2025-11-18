using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressRepository _progressRepository;
        private readonly IOfflineEventRepository _offlineEventRepository;
        private readonly IBadgeRepository _badgeRepository;

        public ProgressController(
            IProgressRepository progressRepository,
            IOfflineEventRepository offlineEventRepository,
            IBadgeRepository badgeRepository)
        {
            _progressRepository = progressRepository;
            _offlineEventRepository = offlineEventRepository;
            _badgeRepository = badgeRepository;
        }

        [HttpPost("sync")]
        public async Task<IActionResult> SyncProgress([FromBody] SyncProgressRequest request)
        {
            // Save offline events
            foreach (var eventItem in request.Events)
            {
                var offlineEvent = new OfflineEvent
                {
                    UserId = request.UserId,
                    EventType = eventItem.EventType,
                    Payload = eventItem.Payload,
                    CreatedAt = DateTime.UtcNow
                };
                await _offlineEventRepository.AddAsync(offlineEvent);
            }

            // Process events and update progress
            var progress = await _progressRepository.GetOrCreateAsync(request.UserId);
            // Map controller OfflineEventRequest to application DTO OfflineEventRequest
            var appEvents = request.Events.Select(e => new OGLH.Application.DTOs.OfflineEventRequest { EventType = e.EventType, Payload = e.Payload });
            var badges = await _badgeRepository.ProcessEventsForBadgesAsync(request.UserId, appEvents);

            await _offlineEventRepository.SaveChangesAsync();
            await _progressRepository.SaveChangesAsync();

            return Ok(new
            {
                message = "Sync successful",
                badges = badges.Select(b => b.BadgeName),
                updates = new { } // Additional progress updates if needed
            });
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetUserProgress(int id)
        {
            var progress = await _progressRepository.GetByUserIdAsync(id);
            var badges = await _badgeRepository.GetUserBadgesAsync(id);

            return Ok(new
            {
                userId = id,
                lessonsCompleted = (progress != null && progress.Completed) ? 1 : 0,
                averageScore = progress?.Score ?? 0,
                badges = badges.Select(b => b.BadgeName)
            });
        }

        [HttpGet("class/{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetClassProgress(int id)
        {
            var studentsProgress = await _progressRepository.GetByClassIdAsync(id);
            var response = studentsProgress.Select(p => new
            {
                userId = p.UserId,
                lessonsCompleted = p.Completed ? 1 : 0,
                averageScore = p.Score ?? 0
            });

            return Ok(new { classId = id, students = response });
        }
    }

    public class SyncProgressRequest
    {
        public int UserId { get; set; }
        public List<OfflineEventRequest> Events { get; set; } = new();
    }

    public class OfflineEventRequest
    {
        public string EventType { get; set; } = null!;
        public string Payload { get; set; } = null!;
    }
}