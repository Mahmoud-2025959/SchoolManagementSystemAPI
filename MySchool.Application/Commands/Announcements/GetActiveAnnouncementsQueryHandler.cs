using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public class GetActiveAnnouncementsQueryHandler
    : IRequestHandler<GetActiveAnnouncementsQuery, IEnumerable<GetAnnouncementDto>>
{
    private readonly IAnnouncementService _announcementService;

    public GetActiveAnnouncementsQueryHandler(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    public async Task<IEnumerable<GetAnnouncementDto>> Handle(
        GetActiveAnnouncementsQuery request,
        CancellationToken cancellationToken)
    {
        return await _announcementService.GetActiveAsync();
    }
}
