using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Teachers.UpdateTeacher
{
    public record UpdateTeacherCommand(string UserId, Guid Id, UpdateTeacherDto Dto) : IRequest<TeacherDto?>;

    public class UpdateTeacherCommandHandler : IRequestHandler<UpdateTeacherCommand, TeacherDto?>
    {
        private readonly ITeacherService _teacherService;

        public UpdateTeacherCommandHandler(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public async Task<TeacherDto?> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = BuildUser(request.UserId);
            return await _teacherService.UpdateAsync(request.Id, request.Dto, user);
        }

        private static System.Security.Claims.ClaimsPrincipal BuildUser(string userId)
        {
            var claims = new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, userId) };
            var identity = new System.Security.Claims.ClaimsIdentity(claims);
            return new System.Security.Claims.ClaimsPrincipal(identity);
        }
    }
}
