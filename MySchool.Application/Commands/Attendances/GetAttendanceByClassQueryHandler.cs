using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class GetAttendanceByClassQueryHandler
    : IRequestHandler<GetAttendanceByClassQuery, IEnumerable<GetAttendanceDto>>
{
    private readonly IAttendanceService _attendanceService;

    public GetAttendanceByClassQueryHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<IEnumerable<GetAttendanceDto>> Handle(
        GetAttendanceByClassQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _attendanceService.GetByClassRoomIdAsync(request.ClassRoomId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
