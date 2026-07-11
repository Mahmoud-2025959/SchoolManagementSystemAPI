using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public record GetStudentByIdQuery(
    string UserId,
    Guid Id
) : IRequest<StudentDto?>;
