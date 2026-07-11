using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record GetExpiredAnnouncementsQuery : IRequest<IEnumerable<GetAnnouncementDto>>;
