using MediatR;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record GetAssignmentSubmissionCountsQuery(
    string UserId,
    Guid? AssignmentId = null,
    Guid? StudentId = null
) : IRequest<int>;
