using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Subjects;

public class GetSubjectByIdQueryHandler
    : IRequestHandler<GetSubjectByIdQuery, GetSubjectDto?>
{
    private readonly ISubjectService _subjectService;

    public GetSubjectByIdQueryHandler(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    public async Task<GetSubjectDto?> Handle(
        GetSubjectByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _subjectService.GetByIdAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
