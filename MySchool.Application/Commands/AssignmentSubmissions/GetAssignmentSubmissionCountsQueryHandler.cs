using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class GetAssignmentSubmissionCountsQueryHandler
    : IRequestHandler<GetAssignmentSubmissionCountsQuery, int>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public GetAssignmentSubmissionCountsQueryHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<int> Handle(
        GetAssignmentSubmissionCountsQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);

        if (request.AssignmentId.HasValue)
            return await _submissionService.GetSubmissionCountByAssignmentIdAsync(request.AssignmentId.Value, user);

        if (request.StudentId.HasValue)
            return await _submissionService.GetSubmissionCountByStudentIdAsync(request.StudentId.Value, user);

        return await _submissionService.GetTotalSubmissionCountAsync();
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
