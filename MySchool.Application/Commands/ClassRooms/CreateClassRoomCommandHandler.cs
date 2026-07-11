using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Commands.ClassRooms;

public class CreateClassRoomCommandHandler : IRequestHandler<CreateClassRoomCommand, ClassRoomDto>
{
    private readonly IClassRoomService _classRoomService;

    public CreateClassRoomCommandHandler(IClassRoomService classRoomService)
    {
        _classRoomService = classRoomService;
    }

    public async Task<ClassRoomDto> Handle(CreateClassRoomCommand request, CancellationToken cancellationToken)
    {
        var dto = new CreateClassRoomDto
        {
            Name = request.Name,
            Grade = request.Grade,
            ClassTeacherId = request.ClassTeacherId
        };

        var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, request.UserId)
        }));

        return await _classRoomService.CreateAsync(dto, claims);
    }
}
