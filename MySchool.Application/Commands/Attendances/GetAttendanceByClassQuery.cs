using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record GetAttendanceByClassQuery(
    string UserId,
    Guid ClassRoomId
) : IRequest<IEnumerable<GetAttendanceDto>>;
