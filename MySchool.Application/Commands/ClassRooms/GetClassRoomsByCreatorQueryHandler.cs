using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.ClassRooms;

public class GetClassRoomsByCreatorQueryHandler : IRequestHandler<GetClassRoomsByCreatorQuery, IEnumerable<ClassRoomDto>>
{
    private readonly IClassRoomService _classRoomService;

    public GetClassRoomsByCreatorQueryHandler(IClassRoomService classRoomService)
    {
        _classRoomService = classRoomService;
    }

    public async Task<IEnumerable<ClassRoomDto>> Handle(GetClassRoomsByCreatorQuery request, CancellationToken cancellationToken)
    {
        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, request.UserId)
        }));

        return await _classRoomService.GetByCreatorIdAsync(request.CreatedById, claims);
    }
}
