using MediatR;
using MySchool.Application.Contracts;

namespace MySchool.Application.Commands.Auth.ChangePassword
{
    public record ChangePasswordCommand(
        string UserId,
        string CurrentPassword,
        string NewPassword
    ) : IRequest;

    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand>
    {
        private readonly IAccountService _accountService;

        public ChangePasswordCommandHandler(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            await _accountService.ChangePasswordAsync(
                request.UserId,
                request.CurrentPassword,
                request.NewPassword);
        }
    }
}
