using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record GetTimeTableByDayQuery(
    string UserId,
    DayOfWeek Day
) : IRequest<IEnumerable<GetTimeTableDto>>;
