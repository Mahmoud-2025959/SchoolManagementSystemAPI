using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Announcements;

public record GetAnnouncementsByCreatorQuery(
    string UserId,
    Guid CreatedById
) : IRequest<IEnumerable<GetAnnouncementDto>>;
