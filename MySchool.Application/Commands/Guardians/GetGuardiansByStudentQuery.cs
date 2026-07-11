using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Guardians;

public record GetGuardiansByStudentQuery(
    string UserId,
    Guid StudentId
) : IRequest<IEnumerable<GetGuardianDto>>;
