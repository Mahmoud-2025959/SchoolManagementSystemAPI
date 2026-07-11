using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public record UpdateEnrollmentCommand(
    Guid Id,
    UpdateEnrollmentDto Dto
) : IRequest<EnrollmentDto>;
