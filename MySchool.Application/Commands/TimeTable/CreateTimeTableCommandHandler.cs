using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.TimeTable;

public class CreateTimeTableCommandHandler
    : IRequestHandler<CreateTimeTableCommand, GetTimeTableDto?>
{
    private readonly ITimeTableService _timeTableService;

    public CreateTimeTableCommandHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<GetTimeTableDto?> Handle(
        CreateTimeTableCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _timeTableService.CreateAsync(request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
