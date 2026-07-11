using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record UpdateAnnouncementCommand(
    string UserId,
    Guid Id,
    UpdateAnnouncementDto Dto
) : IRequest<GetAnnouncementDto?>;
