using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.ClassRooms;

public class GetClassRoomByIdQuery : IRequest<ClassRoomDto>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
}
