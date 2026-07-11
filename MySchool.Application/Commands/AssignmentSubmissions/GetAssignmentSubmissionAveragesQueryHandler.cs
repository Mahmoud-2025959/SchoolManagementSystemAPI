using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class GetAssignmentSubmissionAveragesQueryHandler
    : IRequestHandler<GetAssignmentSubmissionAveragesQuery, double>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public GetAssignmentSubmissionAveragesQueryHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<double> Handle(
        GetAssignmentSubmissionAveragesQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);

        if (request.AssignmentId.HasValue)
            return await _submissionService.GetAverageGradeByAssignmentIdAsync(request.AssignmentId.Value, user);

        if (request.StudentId.HasValue)
            return await _submissionService.GetAverageGradeByStudentIdAsync(request.StudentId.Value, user);

        return await _submissionService.GetOverallAverageGradeAsync();
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
