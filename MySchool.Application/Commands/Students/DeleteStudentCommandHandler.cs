using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Students;

public class DeleteStudentCommandHandler
    : IRequestHandler<DeleteStudentCommand, bool>
{
    private readonly IStudentService _studentService;

    public DeleteStudentCommandHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<bool> Handle(
        DeleteStudentCommand request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _studentService.DeleteAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
