using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.ClassRooms;

public class GetClassRoomByIdQueryHandler : IRequestHandler<GetClassRoomByIdQuery, ClassRoomDto>
{
    private readonly IClassRoomService _classRoomService;

    public GetClassRoomByIdQueryHandler(IClassRoomService classRoomService)
    {
        _classRoomService = classRoomService;
    }

    public async Task<ClassRoomDto> Handle(GetClassRoomByIdQuery request, CancellationToken cancellationToken)
    {
        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, request.UserId)
        }));

        return await _classRoomService.GetByIdAsync(request.Id, claims);
    }
}
