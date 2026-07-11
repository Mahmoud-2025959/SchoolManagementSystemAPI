using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Teachers.CreateTeacher;
using MySchool.Application.Commands.Teachers.DeleteTeacher;
using MySchool.Application.Commands.Teachers.GetAllTeachers;
using MySchool.Application.Commands.Teachers.GetTeacherById;
using MySchool.Application.Commands.Teachers.UpdateTeacher;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TeachersController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllTeachersQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetTeacherByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTeacherDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new CreateTeacherCommand(userId, dto));
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTeacherDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new UpdateTeacherCommand(userId, id, dto));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteTeacherCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
