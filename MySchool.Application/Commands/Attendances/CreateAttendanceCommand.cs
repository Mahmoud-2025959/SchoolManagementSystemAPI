using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record CreateAttendanceCommand(
    string UserId,
    CreateAttendanceDto Dto
) : IRequest<GetAttendanceDto>;
