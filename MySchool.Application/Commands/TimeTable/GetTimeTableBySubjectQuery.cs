using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record GetTimeTableBySubjectQuery(
    string UserId,
    Guid SubjectId
) : IRequest<IEnumerable<GetTimeTableDto>>;
