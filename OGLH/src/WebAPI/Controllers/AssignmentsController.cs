using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;
using OGLH.Api.Extensions;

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
        private readonly IEnrollmentRepository _enrollmentRepository;

        public AssignmentsController(
            IAssignmentRepository assignmentRepository,
            IClassRepository classRepository,
            ILessonRepository lessonRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _assignmentRepository = assignmentRepository;
            _classRepository = classRepository;
            _lessonRepository = lessonRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        /// <summary>
        /// List assignments for the current teacher. Uses authenticated user from JWT.
        /// </summary>
        [HttpGet("teacher")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherAssignments()
        {
            var teacherId = this.GetCurrentUserIdOrThrow();
            var assignments = await _assignmentRepository.GetByTeacherIdAsync(teacherId);

            var responseList = new List<object>();

            foreach(var a in assignments)
            {
                var statuses = await _assignmentRepository.GetStudentStatusesAsync(a.Id);
                var totalEnrolled = a.Class?.Enrollments?.Count ?? 0;
                var completedCount = statuses.Count(s => s.Status == "Completed");

                string assignmentStatus = "Active";
                if (completedCount > 0 && completedCount < totalEnrolled)
                    assignmentStatus = "Collecting";
                else if (totalEnrolled > 0 && completedCount >= totalEnrolled)
                    assignmentStatus = "Needs Review";
                
                responseList.Add(new
                {
                    assignmentId = a.Id,
                    lessonId = a.LessonId,
                    lessonTitle = a.Lesson?.Title ?? "—",
                    classId = a.ClassId,
                    className = a.Class?.Name ?? "—",
                    assignedAt = a.AssignedAt,
                    hasGame = !string.IsNullOrEmpty(a.GameConfig),
                    status = assignmentStatus
                });
            }

            return Ok(responseList);
        }

        [HttpGet("student")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentAssignments()
        {
            var studentId = this.GetCurrentUserIdOrThrow();
            var assignments = await _assignmentRepository.GetByStudentIdAsync(studentId);
            
            var responses = new List<object>();
            foreach (var a in assignments)
            {
                var status = await _assignmentRepository.GetStatusAsync(a.Id, studentId);
                responses.Add(new
                {
                    assignmentId = a.Id,
                    lessonId = a.LessonId,
                    lessonTitle = a.Lesson?.Title ?? "—",
                    classId = a.ClassId,
                    className = a.Class?.Name ?? "—",
                    assignedAt = a.AssignedAt,
                    hasGame = !string.IsNullOrEmpty(a.GameConfig),
                    isCompleted = status?.Status == "Completed",
                    score = status?.Score
                });
            }

            return Ok(responses);
        }

        [HttpPost("assign/{lessonId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> AssignLesson(int lessonId, [FromBody] AssignLessonRequest request)
        {
            var teacherId = this.GetCurrentUserIdOrThrow();
            var lesson = await _lessonRepository.GetByIdAsync(lessonId);
            if (lesson == null)
                return NotFound(new { message = "Lesson not found" });

            var class_ = await _classRepository.GetByIdAsync(request.ClassId);
            if (class_ == null)
                return NotFound(new { message = "Class not found" });

            if (class_.TeacherId != teacherId)
                return StatusCode(403, new { message = "You can only assign lessons to your own classes." });

            var assignment = new Assignment
            {
                LessonId = lessonId,
                ClassId = request.ClassId,
                AssignedBy = teacherId,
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
            var teacherId = this.GetCurrentUserIdOrThrow();
            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null)
                return NotFound(new { message = "Assignment not found" });
            if (assignment.AssignedBy != teacherId && assignment.Class?.TeacherId != teacherId)
                return StatusCode(403, new { message = "You do not have access to this assignment." });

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

        [HttpPost("{assignmentId}/submit")]
        public async Task<IActionResult> SubmitAssignment(int assignmentId, [FromBody] SubmitAssignmentRequest request)
        {
            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null)
                return NotFound(new { message = "Assignment not found" });

            var enrollment = await _enrollmentRepository.GetByStudentAndClassAsync(request.StudentId, assignment.ClassId);
            if (enrollment == null)
                return BadRequest(new { message = "Student not enrolled in this class" });

            var existing = await _assignmentRepository.GetStatusAsync(assignmentId, request.StudentId);
            if (existing != null)
                return BadRequest(new { message = "Already submitted" });

            var status = new AssignmentStatus { AssignmentId = assignmentId, StudentId = request.StudentId, Status = "Completed", CompletedAt = DateTime.UtcNow };
            await _assignmentRepository.AddAsync(status);
            await _assignmentRepository.SaveChangesAsync();
            return Ok(new { message = "Submitted successfully" });
        }

        [HttpPatch("{assignmentId}/grade")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GradeAssignment(int assignmentId, [FromBody] GradeAssignmentRequest request)
        {
            var teacherId = this.GetCurrentUserIdOrThrow();
            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null)
                return NotFound(new { message = "Assignment not found" });
            if (assignment.AssignedBy != teacherId && assignment.Class?.TeacherId != teacherId)
                return StatusCode(403, new { message = "You do not have access to grade this assignment." });

            var status = await _assignmentRepository.GetStatusAsync(assignmentId, request.StudentId);
            if (status == null)
                return NotFound(new { message = "No submission found" });

            status.Score = request.Score;
            status.CompletedAt ??= DateTime.UtcNow;
            await _assignmentRepository.SaveChangesAsync();
            return Ok(new { message = "Graded successfully", score = request.Score });
        }
    }

    public class SubmitAssignmentRequest { public int StudentId { get; set; } }
    public class GradeAssignmentRequest { public int StudentId { get; set; } public int Score { get; set; } }

    public class AssignLessonRequest
    {
        public int ClassId { get; set; }
    }
}