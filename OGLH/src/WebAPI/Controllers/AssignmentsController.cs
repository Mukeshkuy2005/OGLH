using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IClassRepository _classRepository;
        private readonly ILessonRepository _lessonRepository;

        public AssignmentsController(
            IAssignmentRepository assignmentRepository,
            IClassRepository classRepository,
            ILessonRepository lessonRepository)
        {
            _assignmentRepository = assignmentRepository;
            _classRepository = classRepository;
            _lessonRepository = lessonRepository;
        }

        [HttpPost("assign/{lessonId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> AssignLesson(int lessonId, [FromBody] AssignLessonRequest request)
        {
            var lesson = await _lessonRepository.GetByIdAsync(lessonId);
            if (lesson == null)
            {
                return NotFound(new { message = "Lesson not found" });
            }

            var class_ = await _classRepository.GetByIdAsync(request.ClassId);
            if (class_ == null)
            {
                return NotFound(new { message = "Class not found" });
            }

            var assignment = new Assignment
            {
                LessonId = lessonId,
                ClassId = request.ClassId,
                AssignedBy = request.AssignedBy,
                AssignedAt = DateTime.UtcNow
            };

            await _assignmentRepository.AddAsync(assignment);
            await _assignmentRepository.SaveChangesAsync();

            return Ok(new { message = "Lesson assigned successfully", assignmentId = assignment.Id });
        }

        [HttpGet("{assignmentId}/status")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetAssignmentStatus(int assignmentId)
        {
            var statuses = await _assignmentRepository.GetStudentStatusesAsync(assignmentId);
            var response = statuses.Select(s => new
            {
                studentId = s.StudentId,
                status = s.Status.ToString(),
                score = s.Score,
                completedAt = s.CompletedAt
            });

            return Ok(response);
        }
    }

    public class AssignLessonRequest
    {
        public int ClassId { get; set; }
        public int AssignedBy { get; set; }
    }
}