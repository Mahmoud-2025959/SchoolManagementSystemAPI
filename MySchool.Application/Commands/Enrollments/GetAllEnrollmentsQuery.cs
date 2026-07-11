using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public record GetAllEnrollmentsQuery : IRequest<IEnumerable<EnrollmentDto>>;
