using Microsoft.AspNetCore.Mvc;
using OGLH.Application.DTOs;
using OGLH.Application.Interfaces;
using OGLH.Domain.Entities;
using OGLH.Shared.Exceptions;

namespace OGLH.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        private readonly IAuditLogRepository _auditLog;

        public AuthController(IUserService userService, IJwtService jwtService, IAuditLogRepository auditLog)
        {
            _userService = userService;
            _jwtService = jwtService;
            _auditLog = auditLog;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto registerDto)
        {
            if (!new[] { "Student", "Teacher", "School" }.Contains(registerDto.Role))
            {
                return BadRequest(new { message = "Invalid role. Must be Student, Teacher, or School" });
            }

            try
            {
                var result = await _userService.RegisterAsync(registerDto);
                var user = result.User;
                if (user != null)
                {
                    var tokenTuple = _jwtService.GenerateToken(user);
                    await _auditLog.AddAsync(new AuditLog { UserId = user.Id, Action = "Register", Details = System.Text.Json.JsonSerializer.Serialize(new { role = user.Role }), Timestamp = DateTime.UtcNow });
                    await _auditLog.SaveChangesAsync();
                    return Ok(new { 
                        message = "Registration successful",
                        token = tokenTuple.Token,
                        user = new { id = user.Id, username = user.Username, role = user.Role, schoolId = user.SchoolId }
                    });
                }
                return Ok(new { message = "Registration successful", user = (object?)null });
            }
            catch (ApplicationException ex)
            {
                throw new ApiException(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            try
            {
                var result = await _userService.LoginAsync(loginDto);

                if (!result.Success || result.User == null)
                    return Unauthorized(new { message = result.Message });

                var tokenTuple = _jwtService.GenerateToken(result.User);
                await _auditLog.AddAsync(new AuditLog { UserId = result.User.Id, Action = "Login", Details = "{}", Timestamp = DateTime.UtcNow });
                await _auditLog.SaveChangesAsync();

                return Ok(new {
                    token = tokenTuple.Token,
                    user = new {
                        id = result.User.Id,
                        username = result.User.Username,
                        role = result.User.Role,
                        schoolId = result.User.SchoolId
                    }
                });
            }
            catch (ApplicationException ex)
            {
                throw new ApiException(ex.Message, 401);
            }
        }
    }
}
