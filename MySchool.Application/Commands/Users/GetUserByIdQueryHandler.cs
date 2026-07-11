using MediatR;
using MySchool.Application.Contracts;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Users;

public class GetUserByIdQueryHandler
    : IRequestHandler<GetUserByIdQuery, ApplicationUser>
{
    private readonly IUserService _userService;

    public GetUserByIdQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<ApplicationUser> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _userService.GetUserbyId(request.Id);
    }
}
