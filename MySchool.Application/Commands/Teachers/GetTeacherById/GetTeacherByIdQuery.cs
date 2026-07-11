using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Teachers.GetTeacherById
{
    public record GetTeacherByIdQuery(string UserId, Guid Id) : IRequest<TeacherDto?>;

    public class GetTeacherByIdQueryHandler : IRequestHandler<GetTeacherByIdQuery, TeacherDto?>
    {
        private readonly ITeacherService _teacherService;

        public GetTeacherByIdQueryHandler(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public async Task<TeacherDto?> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
        {
            var user = BuildUser(request.UserId);
            return await _teacherService.GetByIdAsync(request.Id, user);
        }

        private static System.Security.Claims.ClaimsPrincipal BuildUser(string userId)
        {
            var claims = new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, userId) };
            var identity = new System.Security.Claims.ClaimsIdentity(claims);
            return new System.Security.Claims.ClaimsPrincipal(identity);
        }
    }
}
