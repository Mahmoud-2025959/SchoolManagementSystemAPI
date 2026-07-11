using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public record CreateEnrollmentCommand(
    CreateEnrollmentDto Dto
) : IRequest<EnrollmentDto>;
