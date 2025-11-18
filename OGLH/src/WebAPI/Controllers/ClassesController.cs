using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClassesController : ControllerBase
    {
        private readonly IClassRepository _classRepository;
        private readonly IClassJoinCodeRepository _joinCodeRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public ClassesController(
            IClassRepository classRepository,
            IClassJoinCodeRepository joinCodeRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _classRepository = classRepository;
            _joinCodeRepository = joinCodeRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        [HttpPost("join")]
        public async Task<IActionResult> JoinClass([FromBody] JoinClassRequest request)
        {
            var joinCode = await _joinCodeRepository.GetByCodeAsync(request.Code);
            if (joinCode == null || joinCode.ExpiresAt < DateTime.UtcNow)
            {
                return BadRequest(new { message = "Invalid or expired join code" });
            }

            var existingEnrollment = await _enrollmentRepository.GetByStudentAndClassAsync(request.StudentId, joinCode.ClassId);
            if (existingEnrollment != null)
            {
                return BadRequest(new { message = "Student is already enrolled in this class" });
            }

            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                ClassId = joinCode.ClassId,
                EnrolledAt = DateTime.UtcNow
            };

            await _enrollmentRepository.AddAsync(enrollment);
            await _enrollmentRepository.SaveChangesAsync();

            return Ok(new { message = "Joined successfully", classId = joinCode.ClassId });
        }

        [HttpGet("{teacherId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherClasses(int teacherId)
        {
            var classes = await _classRepository.GetByTeacherIdAsync(teacherId);
            var response = classes.Select(c => new
            {
                classId = c.Id,
                name = c.Name,
                grade = c.Grade,
                subject = c.Subject
            });

            return Ok(response);
        }
    }

    public class JoinClassRequest
    {
        public int StudentId { get; set; }
        public string Code { get; set; } = null!;
    }
}