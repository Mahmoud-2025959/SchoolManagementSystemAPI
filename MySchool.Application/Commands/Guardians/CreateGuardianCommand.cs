using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Guardians;

public record CreateGuardianCommand(
    string UserId,
    CreateGuardianDto Dto
) : IRequest<GetGuardianDto?>;
