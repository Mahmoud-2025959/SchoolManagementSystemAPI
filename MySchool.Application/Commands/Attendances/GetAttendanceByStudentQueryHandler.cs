using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class GetAttendanceByStudentQueryHandler
    : IRequestHandler<GetAttendanceByStudentQuery, IEnumerable<GetAttendanceDto>>
{
    private readonly IAttendanceService _attendanceService;

    public GetAttendanceByStudentQueryHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<IEnumerable<GetAttendanceDto>> Handle(
        GetAttendanceByStudentQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _attendanceService.GetByStudentIdAsync(request.StudentId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
