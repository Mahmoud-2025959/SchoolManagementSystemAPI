using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO.AuthDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO.AuthDTO.Command
{
    public record LoginCommand(LoginRequest dto) : IRequest<AuthResponse>;

    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
    {
        private readonly IAccountService _authService;
        public LoginCommandHandler(IAccountService authService) => _authService = authService;

        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            return await _authService.LoginAsync(request.dto);
        }
    }
}

//}
//public record RegisterCommand(RegisterRequest dto) : IRequest<AuthResponse>;

//public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
//{
//    private readonly IAccountService _authService;
//    public RegisterCommandHandler(IAccountService authService) => _authService = authService;

//    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
//    {
//        return await _authService.RegisterAsync(request.dto);
//    }
//}