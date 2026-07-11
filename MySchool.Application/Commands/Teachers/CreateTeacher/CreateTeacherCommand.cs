using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Teachers.CreateTeacher
{
    public record CreateTeacherCommand(string UserId, CreateTeacherDto Dto) : IRequest<TeacherDto>;

    public class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, TeacherDto>
    {
        private readonly ITeacherService _teacherService;

        public CreateTeacherCommandHandler(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public async Task<TeacherDto> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = BuildUser(request.UserId);
            return await _teacherService.CreateAsync(request.Dto, user);
        }

        private static System.Security.Claims.ClaimsPrincipal BuildUser(string userId)
        {
            var claims = new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, userId) };
            var identity = new System.Security.Claims.ClaimsIdentity(claims);
            return new System.Security.Claims.ClaimsPrincipal(identity);
        }
    }
}
