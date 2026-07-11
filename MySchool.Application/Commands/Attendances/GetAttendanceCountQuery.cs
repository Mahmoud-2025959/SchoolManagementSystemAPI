using MediatR;

namespace MySchool.Application.Commands.Attendances;

public record GetAttendanceCountQuery(
    string UserId,
    Guid? StudentId = null,
    Guid? ClassRoomId = null,
    DateTime? From = null,
    DateTime? To = null
) : IRequest<int>;
