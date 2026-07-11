using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.TimeTable;

public class GetTimeTableByClassRoomQueryHandler
    : IRequestHandler<GetTimeTableByClassRoomQuery, IEnumerable<GetTimeTableDto>>
{
    private readonly ITimeTableService _timeTableService;

    public GetTimeTableByClassRoomQueryHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<IEnumerable<GetTimeTableDto>> Handle(
        GetTimeTableByClassRoomQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _timeTableService.GetByClassRoomIdAsync(request.ClassRoomId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
