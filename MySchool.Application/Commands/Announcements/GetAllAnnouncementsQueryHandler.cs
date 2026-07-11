using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public class GetAllAnnouncementsQueryHandler
    : IRequestHandler<GetAllAnnouncementsQuery, IEnumerable<GetAnnouncementDto>>
{
    private readonly IAnnouncementService _announcementService;

    public GetAllAnnouncementsQueryHandler(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    public async Task<IEnumerable<GetAnnouncementDto>> Handle(
        GetAllAnnouncementsQuery request,
        CancellationToken cancellationToken)
    {
        return await _announcementService.GetAllAsync();
    }
}
