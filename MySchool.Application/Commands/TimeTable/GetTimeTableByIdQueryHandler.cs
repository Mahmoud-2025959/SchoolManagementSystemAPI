using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.TimeTable;

public class GetTimeTableByIdQueryHandler
    : IRequestHandler<GetTimeTableByIdQuery, GetTimeTableDto?>
{
    private readonly ITimeTableService _timeTableService;

    public GetTimeTableByIdQueryHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<GetTimeTableDto?> Handle(
        GetTimeTableByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _timeTableService.GetByIdAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
