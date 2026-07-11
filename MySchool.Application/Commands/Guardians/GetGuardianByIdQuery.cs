using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Guardians;

public record GetGuardianByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetGuardianDto?>;
