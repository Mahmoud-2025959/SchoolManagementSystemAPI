using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.GradeRecords;

public class CreateGradeRecordCommandHandler
    : IRequestHandler<CreateGradeRecordCommand, GetGradeRecordDto>
{
    private readonly IGradeRecordService _gradeRecordService;

    public CreateGradeRecordCommandHandler(IGradeRecordService gradeRecordService)
    {
        _gradeRecordService = gradeRecordService;
    }

    public async Task<GetGradeRecordDto> Handle(
        CreateGradeRecordCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _gradeRecordService.CreateAsync(request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
