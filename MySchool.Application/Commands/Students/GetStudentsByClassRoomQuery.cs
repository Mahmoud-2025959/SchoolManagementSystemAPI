using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public record GetStudentsByClassRoomQuery(
    string UserId,
    Guid ClassRoomId
) : IRequest<IEnumerable<StudentDto>>;
