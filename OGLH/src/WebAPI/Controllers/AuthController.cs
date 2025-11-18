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

        public AuthController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto registerDto)
        {
            if (!new[] { "Student", "Teacher" }.Contains(registerDto.Role))
            {
                return BadRequest(new { message = "Invalid role. Must be either Student or Teacher" });
            }

            try
            {
                var result = await _userService.RegisterAsync(registerDto);
                var user = result.User;
                return Ok(new { 
                    message = "Registration successful",
                    user = new {
                        id = user?.Id,
                        username = user?.Username,
                        role = user?.Role
                    }
                });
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

                return Ok(new {
                    token = tokenTuple.Token,
                    user = new {
                        id = result.User.Id,
                        username = result.User.Username,
                        role = result.User.Role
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
