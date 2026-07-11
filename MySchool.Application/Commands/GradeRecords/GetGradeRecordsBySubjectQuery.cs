using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record GetGradeRecordsBySubjectQuery(
    string UserId,
    Guid SubjectId
) : IRequest<IEnumerable<GetGradeRecordDto>>;
