using MediatR;
using MySchool.Application.Contracts;
using MySchool.Domain.Entities;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class GetAssignmentSubmissionsByStudentQueryHandler
    : IRequestHandler<GetAssignmentSubmissionsByStudentQuery, IEnumerable<AssigmentSubmission>>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public GetAssignmentSubmissionsByStudentQueryHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<IEnumerable<AssigmentSubmission>> Handle(
        GetAssignmentSubmissionsByStudentQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _submissionService.GetSubmissionsByStudentIdAsync(request.StudentId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
