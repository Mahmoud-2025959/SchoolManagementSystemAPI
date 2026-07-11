using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.ClassRooms;

public class UpdateClassRoomCommand : IRequest<ClassRoomDto>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Grade { get; set; }
    public Guid? ClassTeacherId { get; set; }
    public string UserId { get; set; } = string.Empty;
}
