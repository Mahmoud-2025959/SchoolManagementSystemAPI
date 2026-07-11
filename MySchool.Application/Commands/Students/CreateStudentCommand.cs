using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public record CreateStudentCommand(
    string UserId,
    CreateStudentDto Dto
) : IRequest<StudentDto>;
