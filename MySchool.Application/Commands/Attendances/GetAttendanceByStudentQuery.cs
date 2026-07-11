using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record GetAttendanceByStudentQuery(
    string UserId,
    Guid StudentId
) : IRequest<IEnumerable<GetAttendanceDto>>;
