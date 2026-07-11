using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.GradeRecords;

public class GetGradeRecordsByGradeQueryHandler
    : IRequestHandler<GetGradeRecordsByGradeQuery, IEnumerable<GetGradeRecordDto>>
{
    private readonly IGradeRecordService _gradeRecordService;

    public GetGradeRecordsByGradeQueryHandler(IGradeRecordService gradeRecordService)
    {
        _gradeRecordService = gradeRecordService;
    }

    public async Task<IEnumerable<GetGradeRecordDto>> Handle(
        GetGradeRecordsByGradeQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _gradeRecordService.GetByGradeIdAsync(request.GradeId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
