using MediatR;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record GetAssignmentSubmissionsByStudentQuery(
    string UserId,
    Guid StudentId
) : IRequest<IEnumerable<AssigmentSubmission>>;
