using MediatR;

namespace MySchool.Application.Commands.Guardians;

public record DeleteGuardianCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
