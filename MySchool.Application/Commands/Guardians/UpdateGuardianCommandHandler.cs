using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Guardians;

public class UpdateGuardianCommandHandler
    : IRequestHandler<UpdateGuardianCommand, bool>
{
    private readonly IGuardianService _guardianService;

    public UpdateGuardianCommandHandler(IGuardianService guardianService)
    {
        _guardianService = guardianService;
    }

    public async Task<bool> Handle(
        UpdateGuardianCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _guardianService.UpdateAsync(request.Id, request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
