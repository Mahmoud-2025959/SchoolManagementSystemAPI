using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.TimeTable;

public class GetTimeTableBySubjectQueryHandler
    : IRequestHandler<GetTimeTableBySubjectQuery, IEnumerable<GetTimeTableDto>>
{
    private readonly ITimeTableService _timeTableService;

    public GetTimeTableBySubjectQueryHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<IEnumerable<GetTimeTableDto>> Handle(
        GetTimeTableBySubjectQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _timeTableService.GetBySubjectIdAsync(request.SubjectId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
