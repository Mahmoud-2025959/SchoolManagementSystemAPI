using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public record GetTimeTableByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetTimeTableDto?>;
