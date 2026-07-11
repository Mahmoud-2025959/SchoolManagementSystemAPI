using MediatR;

namespace MySchool.Application.Commands.Assignments;

public record DeleteAssignmentCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
