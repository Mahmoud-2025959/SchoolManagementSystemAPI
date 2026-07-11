using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO.AuthDTO;

namespace MySchool.Application.Commands.Auth.RefreshToken
{
    public record RefreshTokenCommand(
        string Token,
        string DeviceId,
        string DeviceName,
        string IpAddress,
        string UserAgent
    ) : IRequest<AuthResponse>;

    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
    {
        private readonly IAccountService _accountService;

        public RefreshTokenCommandHandler(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await _accountService.RefreshTokenAsync(
                request.Token,
                request.DeviceId,
                request.DeviceName,
                request.IpAddress,
                request.UserAgent);
        }
    }
}
