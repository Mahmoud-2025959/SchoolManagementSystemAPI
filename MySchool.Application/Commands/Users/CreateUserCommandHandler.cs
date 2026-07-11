using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Users;

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, ApplicationUser>
{
    private readonly IUserService _userService;

    public CreateUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<ApplicationUser> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        return await _userService.CreateUser(request.Dto);
    }
}
