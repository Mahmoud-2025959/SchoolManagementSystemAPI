using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public record GetEnrollmentByIdQuery(
    Guid Id
) : IRequest<EnrollmentDto>;
