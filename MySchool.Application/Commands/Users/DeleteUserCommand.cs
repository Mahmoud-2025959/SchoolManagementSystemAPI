using MediatR;

namespace MySchool.Application.Commands.Users;

public record DeleteUserCommand(
    Guid Id
) : IRequest<Unit>;
