using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record CreateAnnouncementCommand(
    string UserId,
    CreateAnnouncementDto Dto
) : IRequest<GetAnnouncementDto?>;
