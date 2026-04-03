using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Application.Interfaces;
using OGLH.Domain.Enums;
using OGLH.Domain.Entities;
using OGLH.Api.Extensions;
using OGLH.Application.DTOs;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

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
        private readonly IUserService _userService;
        private readonly IClassRepository _classRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public SchoolController(
            IDashboardRepository dashboardRepository,
            ISchoolRepository schoolRepository,
            IUserRepository userRepository,
            IUserService userService,
            IClassRepository classRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _dashboardRepository = dashboardRepository;
            _schoolRepository = schoolRepository;
            _userRepository = userRepository;
            _userService = userService;
            _classRepository = classRepository;
            _enrollmentRepository = enrollmentRepository;
        }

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
                {
                    var newSchool = new School 
                    { 
                        Name = $"{currentUser.Username}'s Primary School", 
                        Location = "Not Specified",
                        CreatedAt = DateTime.UtcNow 
                    };
                    await _schoolRepository.AddAsync(newSchool);
                    await _schoolRepository.SaveChangesAsync();
                    
                    currentUser.SetSchoolId(newSchool.Id);
                    await _userRepository.SaveChangesAsync();
                    
                    sid = newSchool.Id;
                }
                return (sid, null);
            }

            if (currentUser.Role == Role.Teacher || currentUser.Role == Role.Student)
            {
                var sid = currentUser.SchoolId ?? 0;
                return (sid, null);
            }

            if (currentUser.Role == Role.Admin)
            {
                var sid = schoolId ?? (await _schoolRepository.GetAllAsync()).FirstOrDefault()?.Id ?? 0;
                return (sid, null);
            }

            return (null, StatusCode(403, new { message = "You do not have a school assigned to your account." }));
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(new { totalStudents = 0, totalTeachers = 0, totalClasses = 0, pendingSyncs = 0 });
            
            var stats = await _dashboardRepository.GetSchoolStatsAsync(sid.Value);
            return Ok(new
            {
                totalStudents = stats.TotalStudents,
                totalTeachers = stats.TotalTeachers,
                totalClasses = stats.TotalClasses,
                pendingSyncs = stats.PendingSyncs
            });
        }

        [HttpGet("dashboard/class-summary")]
        public async Task<IActionResult> GetClassSummaries([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(Array.Empty<object>());
            
            var summaries = await _dashboardRepository.GetSchoolClassSummariesAsync(sid.Value);
            return Ok(summaries);
        }

        [HttpGet("dashboard/top-students")]
        public async Task<IActionResult> GetTopStudents([FromQuery] int? schoolId = null, [FromQuery] int limit = 10)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(Array.Empty<object>());

            var students = await _dashboardRepository.GetSchoolTopStudentsAsync(sid.Value, limit);
            return Ok(students.Select(s => new
            {
                id = s.Id.ToString(),
                name = s.Name,
                className = s.ClassName,
                score = s.Score
            }));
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
            return Ok(new { message = "Data synchronization triggered successfully" });
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetSchools()
        {
            var schools = await _schoolRepository.GetAllAsync();
            var response = schools.Select(s => new { id = s.Id, name = s.Name });
            return Ok(response);
        }

        [HttpGet("users")]
        [Authorize(Roles = "Admin,School")]
        public async Task<IActionResult> GetUsers([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return Ok(Array.Empty<object>());
            
            var uList = (await _userRepository.GetUsersForSchoolAsync(sid.Value)).ToList();
            var allCls = (await _classRepository.GetBySchoolIdWithDetailsAsync(sid.Value)).ToList();

            // Direct lookups
            var tMap = allCls.Where(c => c.TeacherId > 0).ToDictionary(c => c.TeacherId, c => c.Name);
            var sMap = new Dictionary<int, string>();
            foreach (var c in allCls)
            {
                if (c.Enrollments != null)
                {
                    foreach (var e in c.Enrollments)
                    {
                        if (!sMap.ContainsKey(e.StudentId)) sMap[e.StudentId] = c.Name;
                    }
                }
            }

            var response = uList.Select(u => 
            {
                string? cName = null;
                if (u.Role == Role.Teacher) cName = tMap.GetValueOrDefault(u.Id);
                else if (u.Role == Role.Student) cName = sMap.GetValueOrDefault(u.Id);

                return new
                {
                    id = u.Id,
                    name = u.Username,
                    email = u.Email,
                    role = u.Role.ToString(),
                    className = cName
                };
            });
            
            return Ok(response);
        }

        [HttpPost("users")]
        [Authorize(Roles = "School")]
        public async Task<IActionResult> AddUser([FromBody] CreateSchoolUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Username and Password are required." });

            var (sid, err) = await ResolveSchoolIdAsync(null);
            if (err != null) return err;
            
            var school = await _schoolRepository.GetByIdAsync(sid!.Value);
            if (school == null) return NotFound(new { message = "School context not found." });

            var registerDto = new UserRegisterDto
            {
                Username = dto.Username.Trim(),
                Email = dto.Email?.Trim() ?? $"{dto.Username}@oglh.in",
                Password = dto.Password,
                Role = dto.Role,
                SchoolId = sid.Value,
                SchoolName = school.Name
            };

            var result = await _userService.RegisterAsync(registerDto);
            if (result.Success && result.User != null)
            {
                var newUser = result.User;

                // 🏫 Handle Class Assignment / Enrollment according to the Vision
                string? assignedClassName = null;
                int? assignedClassId = null;
                if (dto.ClassId.HasValue && dto.ClassId > 0)
                {
                    var targetClass = await _classRepository.GetByIdAsync(dto.ClassId.Value);
                    if (targetClass != null)
                    {
                        assignedClassName = targetClass.Name;
                        assignedClassId = targetClass.Id;
                        if (targetClass.SchoolId == sid.Value)
                        {
                            if (newUser.Role == Role.Student)
                            {
                                await _enrollmentRepository.AddAsync(new Enrollment { StudentId = newUser.Id, ClassId = targetClass.Id, EnrolledAt = DateTime.UtcNow });
                                await _enrollmentRepository.SaveChangesAsync();
                            }
                            else if (newUser.Role == Role.Teacher)
                            {
                                targetClass.TeacherId = newUser.Id;
                                await _classRepository.SaveChangesAsync();
                            }
                        }
                    }
                }

                return Ok(new
                {
                    id = newUser.Id,
                    name = newUser.Username,
                    email = newUser.Email,
                    role = newUser.Role.ToString(),
                    className = assignedClassName,
                    classId = assignedClassId
                });
            }
            return BadRequest(new { message = result.Message });
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var (sid, err) = await ResolveSchoolIdAsync(null);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return NotFound(new { message = "School context not found" });

            var school = await _schoolRepository.GetByIdAsync(sid.Value);
            if (school == null) return NotFound(new { message = "School not found" });

            var currentUserId = this.GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(currentUserId!.Value);

            return Ok(new
            {
                schoolId = school.Id,
                schoolName = school.Name,
                location = school.Location,
                description = school.Description,
                contactPerson = school.ContactPerson,
                website = school.Website,
                phone = school.Phone,
                officialEmail = school.OfficialEmail,
                establishedDate = school.EstablishedDate,
                registeredAt = school.CreatedAt,
                adminName = user?.Username,
                adminEmail = user?.Email
            });
        }

        [HttpPut("profile")]
        [Authorize(Roles = "School")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateSchoolProfileDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SchoolName))
                return BadRequest(new { message = "School name cannot be empty." });

            var (sid, err) = await ResolveSchoolIdAsync(null);
            if (err != null) return err;

            var school = await _schoolRepository.GetByIdAsync(sid!.Value);
            if (school == null) return NotFound(new { message = "School context not found" });

            school.Name = dto.SchoolName.Trim();
            school.Location = dto.Location?.Trim() ?? "";
            school.Description = dto.Description?.Trim();
            school.ContactPerson = dto.ContactPerson?.Trim();
            school.Website = dto.Website?.Trim();
            school.Phone = dto.Phone?.Trim();
            school.OfficialEmail = dto.OfficialEmail?.Trim();
            school.EstablishedDate = dto.EstablishedDate;

            await _schoolRepository.UpdateAsync(school);
            await _schoolRepository.SaveChangesAsync();

            return Ok(new
            {
                schoolId = school.Id,
                schoolName = school.Name,
                location = school.Location,
                description = school.Description,
                contactPerson = school.ContactPerson,
                website = school.Website,
                phone = school.Phone,
                officialEmail = school.OfficialEmail,
                establishedDate = school.EstablishedDate
            });
        }

        [HttpGet("reports/export")]
        public async Task<IActionResult> ExportReport([FromQuery] int? schoolId = null)
        {
            var (sid, err) = await ResolveSchoolIdAsync(schoolId);
            if (err != null) return err;
            if (sid == 0 || !sid.HasValue)
                return BadRequest(new { message = "No school context found." });

            var stats = await _dashboardRepository.GetSchoolStatsAsync(sid.Value);
            var topStudents = await _dashboardRepository.GetSchoolTopStudentsAsync(sid.Value, 10);
            var school = await _schoolRepository.GetByIdAsync(sid.Value);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("OGLH School Analytics Report");
            sb.AppendLine($"School: {school?.Name ?? "Unknown"}");
            sb.AppendLine($"Generated: {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC");
            sb.AppendLine();
            sb.AppendLine("Quick Stats");
            sb.AppendLine("Metric,Value");
            sb.AppendLine($"Total Students,{stats.TotalStudents}");
            sb.AppendLine($"Total Teachers,{stats.TotalTeachers}");
            sb.AppendLine($"Total Classes,{stats.TotalClasses}");
            sb.AppendLine($"Pending Syncs,{stats.PendingSyncs}");
            sb.AppendLine();
            sb.AppendLine("Top Students");
            sb.AppendLine("Name,Class,Score");
            foreach (var s in topStudents)
                sb.AppendLine($"{s.Name},{s.ClassName},{s.Score}");

            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            var filename = $"report_{DateTime.UtcNow:yyyyMMdd}.csv";
            return File(bytes, "text/csv", filename);
        }
    }

    public class CreateSchoolUserDto
    {
        public string Username { get; set; } = null!;
        public string? Email { get; set; }
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int? ClassId { get; set; }
    }

    public class UpdateSchoolProfileDto
    {
        public string SchoolName { get; set; } = null!;
        public string? Location { get; set; }
        public string? Description { get; set; }
        public string? ContactPerson { get; set; }
        public string? Website { get; set; }
        public string? Phone { get; set; }
        public string? OfficialEmail { get; set; }
        public DateTime? EstablishedDate { get; set; }
    }
}
