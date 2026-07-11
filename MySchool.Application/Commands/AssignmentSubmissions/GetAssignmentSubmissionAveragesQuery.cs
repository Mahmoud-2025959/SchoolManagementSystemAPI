using MediatR;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record GetAssignmentSubmissionAveragesQuery(
    string UserId,
    Guid? AssignmentId = null,
    Guid? StudentId = null
) : IRequest<double>;
