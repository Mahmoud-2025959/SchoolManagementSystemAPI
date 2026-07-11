using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Guardians;

public class GetGuardiansByStudentQueryHandler
    : IRequestHandler<GetGuardiansByStudentQuery, IEnumerable<GetGuardianDto>>
{
    private readonly IGuardianService _guardianService;

    public GetGuardiansByStudentQueryHandler(IGuardianService guardianService)
    {
        _guardianService = guardianService;
    }

    public async Task<IEnumerable<GetGuardianDto>> Handle(
        GetGuardiansByStudentQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _guardianService.GetByStudentIdAsync(request.StudentId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
