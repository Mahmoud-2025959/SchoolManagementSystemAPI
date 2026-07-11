using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class CreateAttendanceCommandHandler
    : IRequestHandler<CreateAttendanceCommand, GetAttendanceDto>
{
    private readonly IAttendanceService _attendanceService;

    public CreateAttendanceCommandHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<GetAttendanceDto> Handle(
        CreateAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _attendanceService.AddAsync(request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
