using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Guardians;

public record UpdateGuardianCommand(
    string UserId,
    Guid Id,
    UpdateGuardianDto Dto
) : IRequest<bool>;
