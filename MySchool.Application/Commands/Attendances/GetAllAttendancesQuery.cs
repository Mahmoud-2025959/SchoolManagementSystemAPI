using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record GetAllAttendancesQuery : IRequest<IEnumerable<GetAttendanceDto>>;
