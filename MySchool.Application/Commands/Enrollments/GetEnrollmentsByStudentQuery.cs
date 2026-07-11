using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public record GetEnrollmentsByStudentQuery(
    Guid StudentId
) : IRequest<IEnumerable<EnrollmentDto>>;
