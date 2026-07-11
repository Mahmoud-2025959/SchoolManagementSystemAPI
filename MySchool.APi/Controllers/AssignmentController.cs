using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Assignments;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class AssignmentController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllAssignmentsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAssignmentByIdQuery { Id = id, UserId = userId });
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssignmentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateAssignmentCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAssignmentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateAssignmentCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteAssignmentCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
