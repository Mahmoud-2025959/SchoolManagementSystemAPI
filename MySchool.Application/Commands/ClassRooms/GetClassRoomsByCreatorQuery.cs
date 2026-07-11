using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.ClassRooms;

public class GetClassRoomsByCreatorQuery : IRequest<IEnumerable<ClassRoomDto>>
{
    public Guid CreatedById { get; set; }
    public string UserId { get; set; } = string.Empty;
}
