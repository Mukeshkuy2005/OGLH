namespace OGLH.Application.DTOs
{
    public class UserRegisterDto
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!; // Student | Teacher | School
        public int? SchoolId { get; set; }
        public string? SchoolName { get; set; }
    }
}
