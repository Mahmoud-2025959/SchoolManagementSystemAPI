using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.ClassRooms;

public class GetAllClassRoomsQueryHandler : IRequestHandler<GetAllClassRoomsQuery, IEnumerable<ClassRoomDto>>
{
    private readonly IClassRoomService _classRoomService;

    public GetAllClassRoomsQueryHandler(IClassRoomService classRoomService)
    {
        _classRoomService = classRoomService;
    }

    public async Task<IEnumerable<ClassRoomDto>> Handle(GetAllClassRoomsQuery request, CancellationToken cancellationToken)
    {
        return await _classRoomService.GetAllAsync();
    }
}
