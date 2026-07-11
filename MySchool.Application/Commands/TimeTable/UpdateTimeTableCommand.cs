using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record UpdateTimeTableCommand(
    string UserId,
    Guid Id,
    UpdateTimeTableDto Dto
) : IRequest<GetTimeTableDto?>;
