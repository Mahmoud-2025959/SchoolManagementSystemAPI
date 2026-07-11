using MediatR;

namespace MySchool.Application.Commands.ClassRooms;

public class DeleteClassRoomCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
}
