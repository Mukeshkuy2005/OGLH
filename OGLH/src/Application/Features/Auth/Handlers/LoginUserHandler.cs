using MediatR;
using OGLH.Application.DTOs;
using OGLH.Application.Features.Auth.Commands;
using OGLH.Application.Interfaces;
using OGLH.Application.Services;

namespace OGLH.Application.Features.Auth.Handlers;

public class LoginUserHandler : IRequestHandler<LoginUserCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepo;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwtService;

    public LoginUserHandler(IUserRepository userRepo, IPasswordHasher hasher, IJwtTokenService jwtService)
    {
        _userRepo = userRepo;
        _hasher = hasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResultDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email);
        if (user == null) throw new ApplicationException("Invalid credentials");
        if (!_hasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt)) throw new ApplicationException("Invalid credentials");

        var token = _jwtService.GenerateToken(user);

        return new AuthResultDto
        {
            Success = true,
            Message = "Login successful",
            User = new UserResponseDto
            {
                Id = Convert.ToInt32(user.Id.ToString().GetHashCode()),
                Username = user.Username,
                Email = user.Email,
                Role = user.Role.ToString()
            },
            Token = token
        };
    }
}