using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record UpdateGradeRecordCommand(
    string UserId,
    Guid Id,
    UpdateGradeRecordDto Dto
) : IRequest<GetGradeRecordDto?>;
