namespace OGLH.Application.DTOs
{
    public class AuthResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public UserResponseDto? User { get; set; }
        public string? Token { get; set; }
    }
}
