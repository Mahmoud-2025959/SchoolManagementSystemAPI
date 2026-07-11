using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Students;

public class GetStudentsByNameQueryHandler
    : IRequestHandler<GetStudentsByNameQuery, IEnumerable<StudentDto>>
{
    private readonly IStudentService _studentService;

    public GetStudentsByNameQueryHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IEnumerable<StudentDto>> Handle(
        GetStudentsByNameQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _studentService.GetByNameAsync(request.Name, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
