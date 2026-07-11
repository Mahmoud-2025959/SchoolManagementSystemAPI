using MediatR;
using MySchool.Application.Contracts;
using MySchool.Domain.Entities;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class GetAssignmentSubmissionsByAssignmentQueryHandler
    : IRequestHandler<GetAssignmentSubmissionsByAssignmentQuery, IEnumerable<AssigmentSubmission>>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public GetAssignmentSubmissionsByAssignmentQueryHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<IEnumerable<AssigmentSubmission>> Handle(
        GetAssignmentSubmissionsByAssignmentQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _submissionService.GetSubmissionsByAssignmentIdAsync(request.AssignmentId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
