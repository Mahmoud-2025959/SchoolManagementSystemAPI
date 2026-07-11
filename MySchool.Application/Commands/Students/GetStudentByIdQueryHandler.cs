using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Students;

public class GetStudentByIdQueryHandler
    : IRequestHandler<GetStudentByIdQuery, StudentDto?>
{
    private readonly IStudentService _studentService;

    public GetStudentByIdQueryHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<StudentDto?> Handle(
        GetStudentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _studentService.GetByIdAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
