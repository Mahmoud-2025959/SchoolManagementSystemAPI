using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Assignments;

public class CreateAssignmentCommandHandler
    : IRequestHandler<CreateAssignmentCommand, AssignmentDto>
{
    private readonly IAssignmentService _assignmentService;

    public CreateAssignmentCommandHandler(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    public async Task<AssignmentDto> Handle(
        CreateAssignmentCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _assignmentService.CreateAsync(request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
