using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record GetAllAnnouncementsQuery : IRequest<IEnumerable<GetAnnouncementDto>>;
