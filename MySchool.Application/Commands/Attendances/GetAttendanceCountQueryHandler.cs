using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class GetAttendanceCountQueryHandler
    : IRequestHandler<GetAttendanceCountQuery, int>
{
    private readonly IAttendanceService _attendanceService;

    public GetAttendanceCountQueryHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<int> Handle(
        GetAttendanceCountQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);

        if (request.StudentId.HasValue)
            return await _attendanceService.GetAttendanceCountByStudentIdAsync(
                request.StudentId.Value, user, request.From, request.To);

        if (request.ClassRoomId.HasValue)
            return await _attendanceService.GetAttendanceCountByClassRoomIdAsync(
                request.ClassRoomId.Value, user, request.From, request.To);

        return 0;
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
