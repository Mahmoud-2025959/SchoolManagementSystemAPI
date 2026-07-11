using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public record UpdateStudentCommand(
    string UserId,
    Guid Id,
    UpdateStudentDTO Dto
) : IRequest<StudentDto?>;
