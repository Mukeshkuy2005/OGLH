using MediatR;
using OGLH.Application.DTOs;
using OGLH.Application.Features.Auth.Commands;
using OGLH.Application.Interfaces;
using OGLH.Application.Services;
using OGLH.Domain.Entities;
using OGLH.Domain.Enums;

namespace OGLH.Application.Features.Auth.Handlers;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IUserRepository _userRepo;
    private readonly IPasswordHasher _hasher;

    public RegisterUserHandler(IUserRepository userRepo, IPasswordHasher hasher)
    {
        _userRepo = userRepo;
        _hasher = hasher;
    }

    public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existing = await _userRepo.GetByEmailAsync(request.Email);
        if (existing != null) throw new ApplicationException("Email already exists");

        var hashResult = _hasher.Hash(request.Password);
        if (!Enum.TryParse<Role>(request.Role, true, out var role))
        {
            role = Role.Student;
        }

        var user = new User(request.Username, request.Email, hashResult.Hash, hashResult.Salt, role);

        await _userRepo.AddAsync(user, cancellationToken);
        await _userRepo.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Username, user.Role.ToString());
    }
}