using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public record GetAttendanceByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetAttendanceDto?>;
