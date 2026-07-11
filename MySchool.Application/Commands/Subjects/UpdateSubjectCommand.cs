using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Subjects;

public record UpdateSubjectCommand(
    string UserId,
    Guid Id,
    UpdateSubjectDto Dto
) : IRequest<GetSubjectDto?>;
