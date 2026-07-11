using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Subjects;

public record GetSubjectByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetSubjectDto?>;
