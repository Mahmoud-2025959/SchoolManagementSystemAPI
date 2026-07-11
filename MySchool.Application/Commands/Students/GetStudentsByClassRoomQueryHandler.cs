using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.Students;

public class GetStudentsByClassRoomQueryHandler
    : IRequestHandler<GetStudentsByClassRoomQuery, IEnumerable<StudentDto>>
{
    private readonly IStudentService _studentService;

    public GetStudentsByClassRoomQueryHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IEnumerable<StudentDto>> Handle(
        GetStudentsByClassRoomQuery request,
        CancellationToken cancellationToken)
    {
        var user = BuildUser(request.UserId);
        return await _studentService.GetByClassRoomIdAsync(request.ClassRoomId, user);
    }

    private static ClaimsPrincipal BuildUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims);
        return new ClaimsPrincipal(identity);
    }
}
