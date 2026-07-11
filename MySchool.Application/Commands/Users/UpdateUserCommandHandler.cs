using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Users;

public class UpdateUserCommandHandler
    : IRequestHandler<UpdateUserCommand, ApplicationUser>
{
    private readonly IUserService _userService;

    public UpdateUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<ApplicationUser> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        return await _userService.UpdateUser(request.Id, request.Dto);
    }
}
