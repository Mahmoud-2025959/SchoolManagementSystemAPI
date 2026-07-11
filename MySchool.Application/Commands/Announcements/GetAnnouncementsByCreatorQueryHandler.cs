using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Announcements;

public class GetAnnouncementsByCreatorQueryHandler
    : IRequestHandler<GetAnnouncementsByCreatorQuery, IEnumerable<GetAnnouncementDto>>
{
    private readonly IAnnouncementService _announcementService;

    public GetAnnouncementsByCreatorQueryHandler(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    public async Task<IEnumerable<GetAnnouncementDto>> Handle(
        GetAnnouncementsByCreatorQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _announcementService.GetByCreatedByAsync(request.CreatedById, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
