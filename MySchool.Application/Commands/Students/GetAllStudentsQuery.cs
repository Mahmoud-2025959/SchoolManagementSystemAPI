using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public record GetAllStudentsQuery : IRequest<IEnumerable<StudentDto>>;
