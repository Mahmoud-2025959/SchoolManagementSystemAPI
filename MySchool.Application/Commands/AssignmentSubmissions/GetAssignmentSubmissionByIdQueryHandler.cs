using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class GetAssignmentSubmissionByIdQueryHandler
    : IRequestHandler<GetAssignmentSubmissionByIdQuery, GetAssigmentSubmissionDto?>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public GetAssignmentSubmissionByIdQueryHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<GetAssigmentSubmissionDto?> Handle(
        GetAssignmentSubmissionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _submissionService.GetByIdAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
