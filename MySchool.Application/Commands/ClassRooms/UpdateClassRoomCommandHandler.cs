using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.ClassRooms;

public class UpdateClassRoomCommandHandler : IRequestHandler<UpdateClassRoomCommand, ClassRoomDto>
{
    private readonly IClassRoomService _classRoomService;

    public UpdateClassRoomCommandHandler(IClassRoomService classRoomService)
    {
        _classRoomService = classRoomService;
    }

    public async Task<ClassRoomDto> Handle(UpdateClassRoomCommand request, CancellationToken cancellationToken)
    {
        var dto = new UpdateClassRoomDto
        {
            Name = request.Name,
            Grade = request.Grade,
            ClassTeacherId = request.ClassTeacherId
        };

        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, request.UserId)
        }));

        return await _classRoomService.UpdateAsync(request.Id, dto, claims);
    }
}
