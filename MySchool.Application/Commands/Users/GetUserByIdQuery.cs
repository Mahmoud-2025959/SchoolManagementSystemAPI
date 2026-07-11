using MediatR;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Users;

public record GetUserByIdQuery(
    Guid Id
) : IRequest<ApplicationUser>;
