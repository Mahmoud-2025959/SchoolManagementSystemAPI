using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Guardians;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class GuardianController : BaseController
    {
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateGuardianDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateGuardianCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetGuardianByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("student/{studentId:guid}")]
        public async Task<IActionResult> GetByStudentId(Guid studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetGuardiansByStudentQuery(userId, studentId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("guardian-user/{guardianUserId:guid}")]
        public async Task<IActionResult> GetByGuardianUserId(Guid guardianUserId)
        {
            var result = await Mediator.Send(new GetGuardiansByUserQuery(guardianUserId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGuardianDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateGuardianCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteGuardianCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
