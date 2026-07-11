using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record GetTimeTableByClassRoomQuery(
    string UserId,
    Guid ClassRoomId
) : IRequest<IEnumerable<GetTimeTableDto>>;
