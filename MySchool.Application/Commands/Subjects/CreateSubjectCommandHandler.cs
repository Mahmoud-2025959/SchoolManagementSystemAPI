using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Subjects;

public class CreateSubjectCommandHandler
    : IRequestHandler<CreateSubjectCommand, GetSubjectDto?>
{
    private readonly ISubjectService _subjectService;

    public CreateSubjectCommandHandler(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    public async Task<GetSubjectDto?> Handle(
        CreateSubjectCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _subjectService.CreateAsync(request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
