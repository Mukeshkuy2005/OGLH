using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Domain.Enums;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ISchoolRepository _school_repository;
        private readonly IClassRepository _classRepository;
        private readonly IDashboardRepository _dashboardRepository;

        public AdminController(
            IUserRepository userRepository,
            IAuditLogRepository auditLogRepository,
            ISchoolRepository schoolRepository,
            IClassRepository classRepository,
            IDashboardRepository dashboardRepository)
        {
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
            _school_repository = schoolRepository;
            _classRepository = classRepository;
            _dashboardRepository = dashboardRepository;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();
            var response = users.Select(u => new
            {
                id = u.Id,
                username = u.Username,
                email = u.Email,
                role = u.Role.ToString()
            });

            return Ok(response);
        }

        [HttpGet("audit/logs")]
        public async Task<IActionResult> GetAuditLogs()
        {
            var logs = await _auditLogRepository.GetAllAsync();
            var response = logs.Select(l => new
            {
                id = l.Id,
                userId = l.UserId,
                action = l.Action,
                details = l.Details,
                timestamp = l.Timestamp
            });

            return Ok(response);
        }

        [HttpGet("schools/subscriptions")]
        public async Task<IActionResult> GetSchoolSubscriptions()
        {
            var subscriptions = await _school_repository.GetAllSubscriptionsAsync();
            var response = subscriptions.Select(s => new
            {
                id = s.Id,
                schoolId = s.SchoolId,
                subscriptionType = s.Type,
                startDate = s.StartDate,
                endDate = s.EndDate,
                status = s.Status
            });

            return Ok(response);
        }

        [HttpPost("schools/subscription")]
        public async Task<IActionResult> UpsertSubscription([FromBody] UpsertSubscriptionRequest request)
        {
            var school = await _school_repository.GetByIdAsync(request.SchoolId);
            if (school == null)
            {
                return NotFound(new { message = "School not found" });
            }

            var subscription = new School.Subscription
            {
                SchoolId = request.SchoolId,
                Type = request.SubscriptionType,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = request.Status
            };

            await _school_repository.UpsertSubscriptionAsync(subscription);
            await _school_repository.SaveChangesAsync();

            return Ok(new { message = "Subscription saved successfully", subscriptionId = subscription.Id });
        }

        [HttpPost("classes/assign-teacher")]
        public async Task<IActionResult> AssignTeacherToClass([FromBody] AssignTeacherRequest request)
        {
            var class_ = await _classRepository.GetByIdAsync(request.ClassId);
            if (class_ == null)
            {
                return NotFound(new { message = "Class not found" });
            }

            var teacher = await _userRepository.GetByIdAsync(request.TeacherId);
            if (teacher == null || teacher.Role != Role.Teacher)
            {
                return BadRequest(new { message = "Invalid teacher ID" });
            }

            var assignmentId = await _classRepository.AssignTeacherAsync(request.ClassId, request.TeacherId);
            await _classRepository.SaveChangesAsync();

            return Ok(new { message = "Teacher assigned successfully", assignmentId });
        }

        [HttpGet("classes/teachers/{classId}")]
        public async Task<IActionResult> GetClassTeachers(int classId)
        {
            var teachers = await _classRepository.GetTeachersAsync(classId);
            var response = teachers.Select(t => new
            {
                classId,
                teacherId = t.Id,
                teacherName = t.Username
            });

            return Ok(response);
        }

        [HttpGet("dashboard/summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var summary = await _dashboardRepository.GetSummaryAsync();
            return Ok(new
            {
                totalSchools = summary.TotalSchools,
                totalStudents = summary.TotalStudents,
                totalTeachers = summary.TotalTeachers,
                activeClasses = summary.ActiveClasses,
                lessonsCreated = summary.LessonsCreated,
                assignments = summary.Assignments
            });
        }
    }

    public class UpsertSubscriptionRequest
    {
        public int SchoolId { get; set; }
        public string SubscriptionType { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = null!;
    }

    public class AssignTeacherRequest
    {
        public int ClassId { get; set; }
        public int TeacherId { get; set; }
    }
}