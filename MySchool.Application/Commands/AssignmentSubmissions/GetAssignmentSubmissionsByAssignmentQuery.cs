using MediatR;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record GetAssignmentSubmissionsByAssignmentQuery(
    string UserId,
    Guid AssignmentId
) : IRequest<IEnumerable<AssigmentSubmission>>;
