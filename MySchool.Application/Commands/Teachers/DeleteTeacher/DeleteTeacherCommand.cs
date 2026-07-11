using MediatR;
using MySchool.Application.Contracts;

namespace MySchool.Application.Commands.Teachers.DeleteTeacher
{
    public record DeleteTeacherCommand(string UserId, Guid Id) : IRequest<bool>;

    public class DeleteTeacherCommandHandler : IRequestHandler<DeleteTeacherCommand, bool>
    {
        private readonly ITeacherService _teacherService;

        public DeleteTeacherCommandHandler(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public async Task<bool> Handle(DeleteTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = BuildUser(request.UserId);
            return await _teacherService.DeleteAsync(request.Id, user);
        }

        private static System.Security.Claims.ClaimsPrincipal BuildUser(string userId)
        {
            var claims = new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, userId) };
            var identity = new System.Security.Claims.ClaimsIdentity(claims);
            return new System.Security.Claims.ClaimsPrincipal(identity);
        }
    }
}
