using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record UpdateAttendanceCommand(
    string UserId,
    Guid Id,
    UpdateAttendanceDto Dto
) : IRequest<GetAttendanceDto?>;
