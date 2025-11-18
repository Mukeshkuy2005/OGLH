using OGLH.Domain.Entities;

namespace OGLH.Application.Services;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}