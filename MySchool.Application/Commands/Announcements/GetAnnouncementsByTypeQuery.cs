using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record GetAnnouncementsByTypeQuery(
    string UserId,
    string TargetType
) : IRequest<IEnumerable<GetAnnouncementDto>>;
