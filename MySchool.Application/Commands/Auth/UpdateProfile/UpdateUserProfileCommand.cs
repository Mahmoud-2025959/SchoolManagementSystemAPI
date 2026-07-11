using MediatR;
using MySchool.Application.DTO.AuthDTO;
using MySchool.Application.Models;

namespace MySchool.Application.Commands.Auth.UpdateProfile;

public record UpdateUserProfileCommand : IRequest<Result>
{
    public Guid Id { get; init; }
    public string? UserName { get; init; }
    public string? Email { get; init; }
    public string? ProfilePictureUrl { get; init; }
}
