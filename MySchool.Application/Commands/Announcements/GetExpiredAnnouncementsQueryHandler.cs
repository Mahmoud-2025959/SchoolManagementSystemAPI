using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public class GetExpiredAnnouncementsQueryHandler
    : IRequestHandler<GetExpiredAnnouncementsQuery, IEnumerable<GetAnnouncementDto>>
{
    private readonly IAnnouncementService _announcementService;

    public GetExpiredAnnouncementsQueryHandler(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    public async Task<IEnumerable<GetAnnouncementDto>> Handle(
        GetExpiredAnnouncementsQuery request,
        CancellationToken cancellationToken)
    {
        return await _announcementService.GetExpiredAsync();
    }
}
