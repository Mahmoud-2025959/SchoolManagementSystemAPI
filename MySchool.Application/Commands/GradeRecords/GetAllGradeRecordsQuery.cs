using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record GetAllGradeRecordsQuery : IRequest<IEnumerable<GetGradeRecordDto>>;
