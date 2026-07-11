using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record GetTimeTableByTeacherQuery(
    string UserId,
    Guid TeacherId
) : IRequest<IEnumerable<GetTimeTableDto>>;
