using OGLH.Application.DTOs;

namespace OGLH.Application.Interfaces
{
    public interface IJwtService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateToken(UserResponseDto user);
    }
}
