using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.GradeRecords;

public record CreateGradeRecordCommand(
    string UserId,
    CreateGradeRecordDto Dto
) : IRequest<GetGradeRecordDto>;
