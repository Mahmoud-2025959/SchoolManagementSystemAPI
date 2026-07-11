using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Attendances;

public class DeleteAttendanceCommandHandler
    : IRequestHandler<DeleteAttendanceCommand, bool>
{
    private readonly IAttendanceService _attendanceService;

    public DeleteAttendanceCommandHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<bool> Handle(
        DeleteAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _attendanceService.DeleteAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
