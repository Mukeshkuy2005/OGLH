using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Application.Interfaces;
using OGLH.Domain.Enums;
using OGLH.Api.Extensions;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Teacher,School")]
    public class SchoolController : ControllerBase
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly ISchoolRepository _schoolRepository;
        private readonly IUserRepository _userRepository;

        public SchoolController(
            IDashboardRepository dashboardRepository,
            ISchoolRepository schoolRepository,
            IUserRepository userRepository)
        {
            _dashboardRepository = dashboardRepository;
            _schoolRepository = schoolRepository;
            _userRepository = userRepository;
        }

        /// <summary>Resolves school ID: for School role uses current user's SchoolId; for Admin allows optional query.</summary>
        private async Task<(int? schoolId, IActionResult? error)> ResolveSchoolIdAsync([FromQuery] int? schoolId)
        {
            var currentUserId = this.GetCurrentUserId();
            if (currentUserId == null)
                return (null, Unauthorized(new { message = "Not authenticated" }));

            var currentUser = await _userRepository.GetByIdAsync(currentUserId.Value);
            if (currentUser == null)
                return (null, Unauthorized(new { message = "User not found" }));

            if (currentUser.Role == Role.School)
            {
                var sid = currentUser.SchoolId ?? 0;
                if (sid == 0)
                    return (null, StatusCode(403, new { message = "School user has no school assigned." }));
                return (sid, null);
            }

            if (currentUser.Role == Role.Admin)
            {
                var sid = schoolId ?? (await _schoolRepository.GetAllAsync()).FirstOrDefault()?.Id ?? 0;
                return (sid, null);
            }

            return (null, StatusCode(403, new { message = "Only School or Admin can access this resource." }));
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(new { totalStudents = 0, totalTeachers = 0, totalClasses = 0, pendingSyncs = 0 });
            var schoolIdVal = sid.Value;
            var school = await _schoolRepository.GetByIdAsync(schoolIdVal);
            if (school == null)
                return NotFound(new { message = "School not found" });

            var stats = await _dashboardRepository.GetSchoolStatsAsync(schoolIdVal);
            return Ok(new
            {
                totalStudents = stats.TotalStudents,
                totalTeachers = stats.TotalTeachers,
                totalClasses = stats.TotalClasses,
                pendingSyncs = stats.PendingSyncs
            });
        }

        [HttpGet("dashboard/top-students")]
        public async Task<IActionResult> GetTopStudents([FromQuery] int? schoolId = null, [FromQuery] int limit = 10)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(Array.Empty<object>());
            var schoolIdVal = sid.Value;
            var school = await _schoolRepository.GetByIdAsync(schoolIdVal);
            if (school == null)
                return NotFound(new { message = "School not found" });

            var students = await _dashboardRepository.GetSchoolTopStudentsAsync(schoolIdVal, limit);
            return Ok(students.Select(s => new
            {
                id = s.Id.ToString(),
                name = s.Name,
                className = s.ClassName,
                score = s.Score
            }));
        }

        /// <summary>
        /// List all schools. Used by Teacher when creating a class.
        /// </summary>
        [HttpGet("list")]
        public async Task<IActionResult> GetSchools()
        {
            var schools = await _schoolRepository.GetAllAsync();
            var response = schools.Select(s => new { id = s.Id, name = s.Name });
            return Ok(response);
        }

        [HttpGet("sync/pending")]
        public async Task<IActionResult> GetPendingSyncs([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            return Ok(new List<object>());
        }

        [HttpPost("sync/trigger")]
        public async Task<IActionResult> TriggerSync([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            return Ok(new { message = "Sync triggered" });
        }

        /// <summary>List users for the school: school admin, teachers with classes in school, students enrolled in school classes. School and Admin only.</summary>
        [HttpGet("users")]
        [Authorize(Roles = "Admin,School")]
        public async Task<IActionResult> GetUsers([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(Array.Empty<object>());
            var schoolIdVal = sid.Value;
            var users = await _userRepository.GetUsersForSchoolAsync(schoolIdVal);
            var response = users.Select(u => new
            {
                id = u.Id,
                name = u.Username,
                email = u.Email,
                role = u.Role.ToString()
            });
            return Ok(response);
        }
    }
}
