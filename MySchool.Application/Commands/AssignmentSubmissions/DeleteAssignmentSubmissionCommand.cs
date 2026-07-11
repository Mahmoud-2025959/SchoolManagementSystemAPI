using MediatR;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record DeleteAssignmentSubmissionCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
