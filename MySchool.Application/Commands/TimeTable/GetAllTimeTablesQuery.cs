using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record GetAllTimeTablesQuery : IRequest<IEnumerable<GetTimeTableDto>>;
