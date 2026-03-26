using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;
using OGLH.Api.Extensions;
using OGLH.Domain.Enums;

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
        private readonly ISchoolRepository _schoolRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLog;

        public ClassesController(
            IClassRepository classRepository,
            IClassJoinCodeRepository joinCodeRepository,
            IEnrollmentRepository enrollmentRepository,
            ISchoolRepository schoolRepository,
            IUserRepository userRepository,
            IAuditLogRepository auditLog)
        {
            _classRepository = classRepository;
            _joinCodeRepository = joinCodeRepository;
            _enrollmentRepository = enrollmentRepository;
            _schoolRepository = schoolRepository;
            _userRepository = userRepository;
            _auditLog = auditLog;
        }

        [HttpPost]
        [Authorize(Roles = "Teacher,Admin,School")]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassRequest request)
        {
            var currentUserId = this.GetCurrentUserIdOrThrow();
            var currentUser = await _userRepository.GetByIdAsync(currentUserId);
            if (currentUser == null)
                return Unauthorized(new { message = "User not found" });

            var effectiveSchoolId = request.SchoolId;
            if (currentUser.Role == Role.School)
            {
                if (!currentUser.SchoolId.HasValue)
                    return StatusCode(403, new { message = "School user has no school assigned." });
                effectiveSchoolId = currentUser.SchoolId.Value;
            }

            var school = await _schoolRepository.GetByIdAsync(effectiveSchoolId);
            if (school == null)
                return BadRequest(new { message = "School not found" });

            var teacher = await _userRepository.GetByIdAsync(request.TeacherId);
            if (teacher == null || teacher.Role != Role.Teacher)
                return BadRequest(new { message = "Invalid teacher" });

            var class_ = new Class
            {
                Name = request.Name,
                Grade = request.Grade,
                Subject = string.IsNullOrWhiteSpace(request.Subject) ? "General" : request.Subject,
                Section = request.Section?.Trim().ToUpperInvariant(),
                Description = request.Description?.Trim(),
                IsActive = true,
                TeacherId = request.TeacherId,
                SchoolId = effectiveSchoolId,
                CreatedAt = DateTime.UtcNow
            };

            await _classRepository.AddAsync(class_);
            await _classRepository.SaveChangesAsync();

            var joinCode = new ClassJoinCode
            {
                ClassId = class_.Id,
                Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                CreatedAt = DateTime.UtcNow
            };
            await _joinCodeRepository.AddAsync(joinCode);
            await _joinCodeRepository.SaveChangesAsync();
            await _auditLog.AddAsync(new AuditLog { UserId = currentUserId, Action = "CreateClass", Details = System.Text.Json.JsonSerializer.Serialize(new { classId = class_.Id, name = class_.Name }), Timestamp = DateTime.UtcNow });
            await _auditLog.SaveChangesAsync();

            return Ok(new { classId = class_.Id, name = class_.Name, section = class_.Section, grade = class_.Grade, subject = class_.Subject, joinCode = joinCode.Code });
        }

        [HttpGet("join-code/{classId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetJoinCode(int classId)
        {
            var joinCode = await _joinCodeRepository.GetByClassIdAsync(classId);
            if (joinCode == null)
            {
                joinCode = new ClassJoinCode
                {
                    ClassId = classId,
                    Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                    ExpiresAt = DateTime.UtcNow.AddDays(30),
                    CreatedAt = DateTime.UtcNow
                };
                await _joinCodeRepository.AddAsync(joinCode);
                await _joinCodeRepository.SaveChangesAsync();
            }
            return Ok(new { code = joinCode.Code, expiresAt = joinCode.ExpiresAt });
        }

        /// <summary>
        /// Join a class using a join code. Uses authenticated user's ID (Student) from JWT.
        /// Request body: { code } only. StudentId is taken from the token for security.
        /// </summary>
        [HttpPost("join")]
        public async Task<IActionResult> JoinClass([FromBody] JoinClassRequest request)
        {
            var studentId = this.GetCurrentUserId();
            if (studentId == null)
                return Unauthorized(new { message = "Not authenticated" });

            var student = await _userRepository.GetByIdAsync(studentId.Value);
            if (student == null || student.Role != Role.Student)
                return BadRequest(new { message = "Only students can join classes" });

            var joinCode = await _joinCodeRepository.GetByCodeAsync(request.Code.Trim());
            if (joinCode == null || joinCode.ExpiresAt < DateTime.UtcNow)
                return BadRequest(new { message = "Invalid or expired join code" });

            var existingEnrollment = await _enrollmentRepository.GetByStudentAndClassAsync(studentId.Value, joinCode.ClassId);
            if (existingEnrollment != null)
                return BadRequest(new { message = "You are already enrolled in this class" });

            var enrollment = new Enrollment
            {
                StudentId = studentId.Value,
                ClassId = joinCode.ClassId,
                EnrolledAt = DateTime.UtcNow
            };
            await _enrollmentRepository.AddAsync(enrollment);
            await _enrollmentRepository.SaveChangesAsync();
            await _auditLog.AddAsync(new AuditLog { UserId = studentId.Value, Action = "JoinClass", Details = System.Text.Json.JsonSerializer.Serialize(new { classId = joinCode.ClassId, code = request.Code }), Timestamp = DateTime.UtcNow });
            await _auditLog.SaveChangesAsync();
            return Ok(new { message = "Joined successfully", classId = joinCode.ClassId });
        }

        /// <summary>
        /// List classes. Query params: schoolId, teacherId.
        /// - School: lists classes for their school (schoolId optional, uses user's SchoolId).
        /// - Teacher: lists their classes (teacherId optional, uses current user).
        /// - Admin: lists all or filtered by schoolId/teacherId.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetClasses([FromQuery] int? schoolId, [FromQuery] int? teacherId)
        {
            var currentUserId = this.GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized(new { message = "Not authenticated" });

            var currentUser = await _userRepository.GetByIdAsync(currentUserId.Value);
            if (currentUser == null)
                return Unauthorized(new { message = "User not found" });

            IEnumerable<Class> classes;
            if (currentUser.Role == Role.Admin)
            {
                if (schoolId.HasValue)
                    classes = await _classRepository.GetBySchoolIdWithDetailsAsync(schoolId.Value);
                else if (teacherId.HasValue)
                    classes = await _classRepository.GetByTeacherIdWithDetailsAsync(teacherId.Value);
                else
                    classes = await _classRepository.GetAllWithDetailsAsync();
            }
            else if (currentUser.Role == Role.School)
            {
                var sid = schoolId ?? currentUser.SchoolId ?? 0;
                if (sid == 0)
                    return Ok(Array.Empty<object>());
                classes = await _classRepository.GetBySchoolIdWithDetailsAsync(sid);
            }
            else if (currentUser.Role == Role.Teacher)
            {
                var tid = teacherId ?? currentUserId.Value;
                if (tid != currentUserId.Value)
                    return StatusCode(403, new { message = "You can only view your own classes." });
                classes = await _classRepository.GetByTeacherIdWithDetailsAsync(tid);
            }
            else
            {
                return StatusCode(403, new { message = "You do not have permission to list classes." });
            }

            var response = classes.Select(c => new
            {
                classId = c.Id,
                name = c.Name,
                grade = c.Grade,
                subject = c.Subject,
                section = c.Section,
                description = c.Description,
                isActive = c.IsActive,
                teacherId = c.TeacherId,
                schoolId = c.SchoolId,
                teacher = c.Teacher?.Username ?? "—",
                students = c.Enrollments?.Count ?? 0,
                created = c.CreatedAt.ToString("dd MMM yyyy")
            });
            return Ok(response);
        }

        [HttpGet("{teacherId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherClasses(int teacherId)
        {
            var currentUserId = this.GetCurrentUserId();
            if (currentUserId != teacherId && !this.IsInAnyRole("Admin"))
                return StatusCode(403, new { message = "You can only view your own classes." });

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

        /// <summary>
        /// Delete a class. Teacher: own class only. Admin/School: allowed for their scope.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var currentUserId = this.GetCurrentUserIdOrThrow();
            var currentUser = await _userRepository.GetByIdAsync(currentUserId);
            if (currentUser == null)
                return Unauthorized(new { message = "User not found" });

            var class_ = await _classRepository.GetByIdAsync(id);
            if (class_ == null)
                return NotFound(new { message = "Class not found" });

            if (currentUser.Role == Role.Admin)
            { /* allowed */ }
            else if (currentUser.Role == Role.School && currentUser.SchoolId == class_.SchoolId)
            { /* allowed */ }
            else if (currentUser.Role == Role.Teacher && class_.TeacherId == currentUserId)
            { /* allowed */ }
            else
                return StatusCode(403, new { message = "Access denied." });

            await _classRepository.DeleteAsync(id);
            await _classRepository.SaveChangesAsync();
            await _auditLog.AddAsync(new AuditLog { UserId = currentUserId, Action = "DeleteClass", Details = System.Text.Json.JsonSerializer.Serialize(new { classId = id }), Timestamp = DateTime.UtcNow });
            await _auditLog.SaveChangesAsync();
            return Ok(new { message = "Class deleted successfully" });
        }
    }

    public class JoinClassRequest
    {
        public string Code { get; set; } = null!;
    }

    public class CreateClassRequest
    {
        public string Name { get; set; } = null!;
        public int Grade { get; set; }
        public string Subject { get; set; } = "General";
        public string? Section { get; set; }      // e.g. "A", "B", "C"
        public string? Description { get; set; }  // optional description
        public int TeacherId { get; set; }
        public int SchoolId { get; set; }
    }
}