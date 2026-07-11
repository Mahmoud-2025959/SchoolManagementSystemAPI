using MediatR;

namespace MySchool.Application.Commands.TimeTable;

public record DeleteTimeTableCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
