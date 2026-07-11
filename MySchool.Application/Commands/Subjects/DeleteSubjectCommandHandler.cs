using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Subjects;

public class DeleteSubjectCommandHandler
    : IRequestHandler<DeleteSubjectCommand, bool>
{
    private readonly ISubjectService _subjectService;

    public DeleteSubjectCommandHandler(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    public async Task<bool> Handle(
        DeleteSubjectCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _subjectService.DeleteAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
