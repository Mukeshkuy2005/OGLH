using MediatR;
using OGLH.Application.DTOs;

namespace OGLH.Application.Features.Auth.Commands;

public record RegisterUserCommand(string Username, string Email, string Password, string Role) : IRequest<UserDto>;
