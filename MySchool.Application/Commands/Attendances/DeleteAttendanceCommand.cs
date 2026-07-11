using MediatR;

namespace MySchool.Application.Commands.Attendances;

public record DeleteAttendanceCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
