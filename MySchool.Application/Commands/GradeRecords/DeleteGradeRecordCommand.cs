using MediatR;

namespace MySchool.Application.Commands.GradeRecords;

public record DeleteGradeRecordCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
