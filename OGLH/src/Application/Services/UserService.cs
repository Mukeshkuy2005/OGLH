using OGLH.Application.DTOs;
using OGLH.Application.Interfaces;
using OGLH.Domain.Entities;
using OGLH.Domain.Enums;
using OGLH.Shared.Helpers;

namespace OGLH.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository repo, IPasswordHasher passwordHasher)
        {
            _repo = repo;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResultDto> RegisterAsync(UserRegisterDto dto)
        {
            // Validate email
            var existing = await _repo.GetByEmailAsync(dto.Email.ToLowerInvariant());
            if (existing != null)
            {
                return new AuthResultDto 
                { 
                    Success = false, 
                    Message = "Email already registered."
                };
            }

            // Validate role
            if (!Enum.TryParse<Role>(dto.Role, out var role) || 
                (role != Role.Student && role != Role.Teacher))
            {
                return new AuthResultDto 
                { 
                    Success = false, 
                    Message = "Invalid role. Must be either Student or Teacher."
                };
            }

            // Hash password
            var hashResult = _passwordHasher.Hash(dto.Password);

            // Create user
            var user = new User(
                dto.Username.Trim(),
                dto.Email.ToLowerInvariant().Trim(),
                hashResult.Hash,
                hashResult.Salt,
                role
            );

            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();

            return new AuthResultDto
            {
                Success = true,
                Message = "Registration successful",
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role.ToString()
                }
            };
        }

        public async Task<AuthResultDto> LoginAsync(UserLoginDto dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email.ToLowerInvariant().Trim());
            if (user == null)
            {
                return new AuthResultDto 
                { 
                    Success = false, 
                    Message = "Invalid credentials."
                };
            }

            if (!_passwordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt))
            {
                return new AuthResultDto 
                { 
                    Success = false, 
                    Message = "Invalid credentials."
                };
            }

            return new AuthResultDto
            {
                Success = true,
                Message = "Login successful",
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role.ToString()
                }
            };
        }
    }
}
