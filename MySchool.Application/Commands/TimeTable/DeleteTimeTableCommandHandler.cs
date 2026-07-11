using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.TimeTable;

public class DeleteTimeTableCommandHandler
    : IRequestHandler<DeleteTimeTableCommand, bool>
{
    private readonly ITimeTableService _timeTableService;

    public DeleteTimeTableCommandHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<bool> Handle(
        DeleteTimeTableCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _timeTableService.DeleteAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
