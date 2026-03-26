using OGLH.Domain.Enums;

namespace OGLH.Application.DTOs
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Role Role { get; set; }
        public int? SchoolId { get; set; }
    }
}
