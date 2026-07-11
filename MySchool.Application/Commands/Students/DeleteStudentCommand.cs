using MediatR;

namespace MySchool.Application.Commands.Students;

public record DeleteStudentCommand(
    string UserId,
    Guid Id
) : IRequest<bool>;
