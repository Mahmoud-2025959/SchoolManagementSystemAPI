using MediatR;
using MySchool.Application.Contracts;
using System.Security.Claims;

namespace MySchool.Application.Commands.ClassRooms;

public class DeleteClassRoomCommandHandler : IRequestHandler<DeleteClassRoomCommand, bool>
{
    private readonly IClassRoomService _classRoomService;

    public DeleteClassRoomCommandHandler(IClassRoomService classRoomService)
    {
        _classRoomService = classRoomService;
    }

    public async Task<bool> Handle(DeleteClassRoomCommand request, CancellationToken cancellationToken)
    {
        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, request.UserId)
        }));

        return await _classRoomService.DeleteAsync(request.Id, claims);
    }
}
