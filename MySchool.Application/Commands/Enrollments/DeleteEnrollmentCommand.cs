using MediatR;

namespace MySchool.Application.Commands.Enrollments;

public record DeleteEnrollmentCommand(
    Guid Id
) : IRequest<bool>;
