using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Students;

public class UpdateStudentCommandHandler
    : IRequestHandler<UpdateStudentCommand, StudentDto?>
{
    private readonly IStudentService _studentService;

    public UpdateStudentCommandHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<StudentDto?> Handle(
        UpdateStudentCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _studentService.UpdateAsync(request.Id, request.Dto, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
