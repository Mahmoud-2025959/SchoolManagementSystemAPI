using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record GetAttendanceByDateRangeQuery(
    string UserId,
    DateTime From,
    DateTime To,
    Guid? ClassRoomId = null
) : IRequest<IEnumerable<GetAttendanceDto>>;
