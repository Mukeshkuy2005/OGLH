using MediatR;
using OGLH.Application.DTOs;

namespace OGLH.Application.Features.Auth.Commands;

public record LoginUserCommand(string Email, string Password) : IRequest<AuthResultDto>;
