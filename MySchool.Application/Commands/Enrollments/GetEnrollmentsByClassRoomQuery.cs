using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public record GetEnrollmentsByClassRoomQuery(
    Guid ClassRoomId
) : IRequest<IEnumerable<EnrollmentDto>>;
