using MediatR;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Users;

public record CreateUserCommand(
    CreateNewUserDTO Dto
) : IRequest<ApplicationUser>;
