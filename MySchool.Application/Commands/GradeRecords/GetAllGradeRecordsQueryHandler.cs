using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public class GetAllGradeRecordsQueryHandler
    : IRequestHandler<GetAllGradeRecordsQuery, IEnumerable<GetGradeRecordDto>>
{
    private readonly IGradeRecordService _gradeRecordService;

    public GetAllGradeRecordsQueryHandler(IGradeRecordService gradeRecordService)
    {
        _gradeRecordService = gradeRecordService;
    }

    public async Task<IEnumerable<GetGradeRecordDto>> Handle(
        GetAllGradeRecordsQuery request,
        CancellationToken cancellationToken)
    {
        return await _gradeRecordService.GetAllAsync();
    }
}
