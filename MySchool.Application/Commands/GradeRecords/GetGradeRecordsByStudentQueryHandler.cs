using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.GradeRecords;

public class GetGradeRecordsByStudentQueryHandler
    : IRequestHandler<GetGradeRecordsByStudentQuery, IEnumerable<GetGradeRecordDto>>
{
    private readonly IGradeRecordService _gradeRecordService;

    public GetGradeRecordsByStudentQueryHandler(IGradeRecordService gradeRecordService)
    {
        _gradeRecordService = gradeRecordService;
    }

    public async Task<IEnumerable<GetGradeRecordDto>> Handle(
        GetGradeRecordsByStudentQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _gradeRecordService.GetByStudentIdAsync(request.StudentId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
