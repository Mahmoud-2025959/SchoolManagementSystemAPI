using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class GetAttendanceByDateRangeQueryHandler
    : IRequestHandler<GetAttendanceByDateRangeQuery, IEnumerable<GetAttendanceDto>>
{
    private readonly IAttendanceService _attendanceService;

    public GetAttendanceByDateRangeQueryHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<IEnumerable<GetAttendanceDto>> Handle(
        GetAttendanceByDateRangeQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _attendanceService.GetByDateRangeAsync(request.From, request.To, user, request.ClassRoomId);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
