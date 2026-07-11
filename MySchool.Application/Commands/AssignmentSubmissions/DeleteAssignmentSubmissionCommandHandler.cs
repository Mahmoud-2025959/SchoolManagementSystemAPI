using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class DeleteAssignmentSubmissionCommandHandler
    : IRequestHandler<DeleteAssignmentSubmissionCommand, bool>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public DeleteAssignmentSubmissionCommandHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<bool> Handle(
        DeleteAssignmentSubmissionCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _submissionService.DeleteAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
