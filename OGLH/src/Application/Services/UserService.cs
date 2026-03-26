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
        private readonly ISchoolRepository _schoolRepo; // New
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository repo, ISchoolRepository schoolRepo, IPasswordHasher passwordHasher)
        {
            _repo = repo;
            _schoolRepo = schoolRepo;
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
            if (!Enum.TryParse<Role>(dto.Role, true, out var role) || 
                (role != Role.Student && role != Role.Teacher && role != Role.School))
            {
                return new AuthResultDto 
                { 
                    Success = false, 
                    Message = "Invalid role. Must be Student, Teacher, or School."
                };
            }

            // Hash password
            var hashResult = _passwordHasher.Hash(dto.Password);

            // Create user (SchoolId required for School role)
            var schoolId = dto.SchoolId;
            if (role == Role.School && !schoolId.HasValue && !string.IsNullOrEmpty(dto.SchoolName))
            {
                var newSchool = new School 
                { 
                    Name = dto.SchoolName, 
                    Location = "Default Location", 
                    CreatedAt = DateTime.UtcNow 
                };
                await _schoolRepo.AddAsync(newSchool);
                await _schoolRepo.SaveChangesAsync();
                schoolId = newSchool.Id;
            }

            var user = new User(
                dto.Username.Trim(),
                dto.Email.ToLowerInvariant().Trim(),
                hashResult.Hash,
                hashResult.Salt,
                role,
                schoolId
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
                    Role = user.Role,
                    SchoolId = user.SchoolId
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
                    Role = user.Role,
                    SchoolId = user.SchoolId
                }
            };
        }
    }
}
