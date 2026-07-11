using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record GetGradeRecordsByStudentQuery(
    string UserId,
    Guid StudentId
) : IRequest<IEnumerable<GetGradeRecordDto>>;
