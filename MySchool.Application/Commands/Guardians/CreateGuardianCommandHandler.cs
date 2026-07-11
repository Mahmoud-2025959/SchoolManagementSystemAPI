using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Guardians;

public class CreateGuardianCommandHandler
    : IRequestHandler<CreateGuardianCommand, GetGuardianDto?>
{
    private readonly IGuardianService _guardianService;

    public CreateGuardianCommandHandler(IGuardianService guardianService)
    {
        _guardianService = guardianService;
    }

    public async Task<GetGuardianDto?> Handle(
        CreateGuardianCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _guardianService.CreateAsync(request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
