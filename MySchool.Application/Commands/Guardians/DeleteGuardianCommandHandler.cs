using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Guardians;

public class DeleteGuardianCommandHandler
    : IRequestHandler<DeleteGuardianCommand, bool>
{
    private readonly IGuardianService _guardianService;

    public DeleteGuardianCommandHandler(IGuardianService guardianService)
    {
        _guardianService = guardianService;
    }

    public async Task<bool> Handle(
        DeleteGuardianCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _guardianService.DeleteAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
