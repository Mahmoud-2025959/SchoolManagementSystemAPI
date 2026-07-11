using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Announcements;

public class GetAnnouncementsByTypeQueryHandler
    : IRequestHandler<GetAnnouncementsByTypeQuery, IEnumerable<GetAnnouncementDto>>
{
    private readonly IAnnouncementService _announcementService;

    public GetAnnouncementsByTypeQueryHandler(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    public async Task<IEnumerable<GetAnnouncementDto>> Handle(
        GetAnnouncementsByTypeQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _announcementService.GetByTargetTypeAsync(request.TargetType, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
