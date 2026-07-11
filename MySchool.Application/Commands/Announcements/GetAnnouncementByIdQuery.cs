using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record GetAnnouncementByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetAnnouncementDto?>;
