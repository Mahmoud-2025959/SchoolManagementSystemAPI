using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.ClassRooms;

public class GetAllClassRoomsQuery : IRequest<IEnumerable<ClassRoomDto>>
{
}
