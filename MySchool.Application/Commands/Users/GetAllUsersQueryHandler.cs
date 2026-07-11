using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Users;

public class GetAllUsersQueryHandler
    : IRequestHandler<GetAllUsersQuery, IEnumerable<GetAllUsersDTO>>
{
    private readonly IUserService _userService;

    public GetAllUsersQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IEnumerable<GetAllUsersDTO>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        return await _userService.GetAllUsers();
    }
}
