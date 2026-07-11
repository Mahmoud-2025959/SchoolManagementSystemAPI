using MediatR;
using MySchool.Application.Contracts;

namespace MySchool.Application.Commands.Users;

public class DeleteUserCommandHandler
    : IRequestHandler<DeleteUserCommand, Unit>
{
    private readonly IUserService _userService;

    public DeleteUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<Unit> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        await _userService.DeleteUser(request.Id);
        return Unit.Value;
    }
}
