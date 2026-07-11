using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.TimeTable;

public class UpdateTimeTableCommandHandler
    : IRequestHandler<UpdateTimeTableCommand, GetTimeTableDto?>
{
    private readonly ITimeTableService _timeTableService;

    public UpdateTimeTableCommandHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<GetTimeTableDto?> Handle(
        UpdateTimeTableCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _timeTableService.UpdateAsync(request.Id, request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
