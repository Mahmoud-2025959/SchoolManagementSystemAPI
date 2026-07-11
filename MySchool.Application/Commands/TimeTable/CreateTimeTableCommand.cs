using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record CreateTimeTableCommand(
    string UserId,
    CreateTimeTableDto Dto
) : IRequest<GetTimeTableDto?>;
