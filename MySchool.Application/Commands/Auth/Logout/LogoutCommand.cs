using MediatR;
using MySchool.Application.Contracts;

namespace MySchool.Application.Commands.Auth.Logout
{
    public record LogoutCommand(string UserId) : IRequest;

    public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
    {
        private readonly IAccountService _accountService;

        public LogoutCommandHandler(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            await _accountService.LogoutAsync(request.UserId);
        }
    }
}
