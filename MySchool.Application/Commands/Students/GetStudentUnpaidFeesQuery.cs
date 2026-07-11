using MediatR;

namespace MySchool.Application.Commands.Students;

public record GetStudentUnpaidFeesQuery(
    string UserId,
    Guid Id
) : IRequest<bool>;
