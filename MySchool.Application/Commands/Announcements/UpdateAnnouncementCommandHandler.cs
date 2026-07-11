using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Announcements;

public class UpdateAnnouncementCommandHandler
    : IRequestHandler<UpdateAnnouncementCommand, GetAnnouncementDto?>
{
    private readonly IAnnouncementService _announcementService;

    public UpdateAnnouncementCommandHandler(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    public async Task<GetAnnouncementDto?> Handle(
        UpdateAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _announcementService.UpdateAsync(request.Id, request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
