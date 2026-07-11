using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.ClassRooms;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class ClassRoomController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllClassRoomsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetClassRoomByIdQuery { Id = id, UserId = userId });
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClassRoomDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateClassRoomCommand
            {
                Name = dto.Name,
                Grade = dto.Grade,
                ClassTeacherId = dto.ClassTeacherId,
                UserId = userId
            };
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClassRoomDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateClassRoomCommand
            {
                Id = id,
                Name = dto.Name,
                Grade = dto.Grade,
                ClassTeacherId = dto.ClassTeacherId,
                UserId = userId
            };
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("GetByCreatorIdAsync")]
        public async Task<IActionResult> GetClassRoomsWithStudents(Guid classteacherId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetClassRoomsByCreatorQuery { CreatedById = classteacherId, UserId = userId });
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteClassRoomCommand { Id = id, UserId = userId });
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
