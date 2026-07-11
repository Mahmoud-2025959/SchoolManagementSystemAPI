using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record GetGradeRecordsByGradeQuery(
    string UserId,
    Guid GradeId
) : IRequest<IEnumerable<GetGradeRecordDto>>;
