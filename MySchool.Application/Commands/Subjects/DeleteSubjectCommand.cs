using MediatR;

namespace MySchool.Application.Commands.Subjects;

public record DeleteSubjectCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
