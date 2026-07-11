using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Guardians;

public class GetGuardiansByUserQueryHandler
    : IRequestHandler<GetGuardiansByUserQuery, GetGuardianDto?>
{
    private readonly IGuardianService _guardianService;

    public GetGuardiansByUserQueryHandler(IGuardianService guardianService)
    {
        _guardianService = guardianService;
    }

    public async Task<GetGuardianDto?> Handle(
        GetGuardiansByUserQuery request,
        CancellationToken cancellationToken)
    {
        return await _guardianService.GetByGuardianUserIdAsync(request.GuardianUserId);
    }
}
