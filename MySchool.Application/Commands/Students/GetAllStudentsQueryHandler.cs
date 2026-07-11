using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public class GetAllStudentsQueryHandler
    : IRequestHandler<GetAllStudentsQuery, IEnumerable<StudentDto>>
{
    private readonly IStudentService _studentService;

    public GetAllStudentsQueryHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IEnumerable<StudentDto>> Handle(
        GetAllStudentsQuery request,
        CancellationToken cancellationToken)
    {
        return await _studentService.GetAllAsync();
    }
}
