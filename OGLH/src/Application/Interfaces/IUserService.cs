using OGLH.Application.DTOs;

namespace OGLH.Application.Interfaces;

public interface IUserService
{
    Task<AuthResultDto> RegisterAsync(UserRegisterDto dto);
    Task<AuthResultDto> LoginAsync(UserLoginDto dto);
}