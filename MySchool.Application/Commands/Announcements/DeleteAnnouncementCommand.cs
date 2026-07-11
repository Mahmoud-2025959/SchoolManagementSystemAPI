using MediatR;

namespace MySchool.Application.Commands.Announcements;

public record DeleteAnnouncementCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
