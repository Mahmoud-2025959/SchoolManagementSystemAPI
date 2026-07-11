using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Guardians;

public record GetGuardiansByUserQuery(
    Guid GuardianUserId
) : IRequest<GetGuardianDto?>;
