using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class UpdateAssignmentSubmissionCommandHandler
    : IRequestHandler<UpdateAssignmentSubmissionCommand, GetAssigmentSubmissionDto?>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public UpdateAssignmentSubmissionCommandHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<GetAssigmentSubmissionDto?> Handle(
        UpdateAssignmentSubmissionCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _submissionService.UpdateAsync(request.Id, request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
