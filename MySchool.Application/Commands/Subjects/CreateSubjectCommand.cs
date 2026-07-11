using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Subjects;

public record CreateSubjectCommand(
    string UserId,
    CreateSubjectDto Dto
) : IRequest<GetSubjectDto?>;
