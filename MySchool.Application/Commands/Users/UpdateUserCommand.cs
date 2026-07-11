using MediatR;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Users;

public record UpdateUserCommand(
    Guid Id,
    UpdateUserDTO Dto
) : IRequest<ApplicationUser>;
