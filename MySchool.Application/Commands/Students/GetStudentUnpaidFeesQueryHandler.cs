using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.Students;

public class GetStudentUnpaidFeesQueryHandler
    : IRequestHandler<GetStudentUnpaidFeesQuery, bool>
{
    private readonly IStudentService _studentService;

    public GetStudentUnpaidFeesQueryHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<bool> Handle(
        GetStudentUnpaidFeesQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _studentService.HasUnpaidFeesAsync(request.Id, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
