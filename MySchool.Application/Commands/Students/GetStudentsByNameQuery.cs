using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public record GetStudentsByNameQuery(
    string UserId,
    string Name
) : IRequest<IEnumerable<StudentDto>>;
