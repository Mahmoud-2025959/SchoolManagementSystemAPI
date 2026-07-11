using MediatR;
using MySchool.Application.DTO.AuthDTO;

namespace MySchool.Application.Commands.Auth.Login;

public record LoginCommand : IRequest<AuthResponse>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
