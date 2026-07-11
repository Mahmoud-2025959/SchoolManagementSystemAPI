using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class GetAttendanceByIdQueryHandler
    : IRequestHandler<GetAttendanceByIdQuery, GetAttendanceDto?>
{
    private readonly IAttendanceService _attendanceService;

    public GetAttendanceByIdQueryHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<GetAttendanceDto?> Handle(
        GetAttendanceByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _attendanceService.GetByIdAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
