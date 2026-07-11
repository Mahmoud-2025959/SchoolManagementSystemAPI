using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record GetGradeRecordByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetGradeRecordDto?>;
