using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Enrollments;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class EnrollmentsController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllEnrollmentsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await Mediator.Send(new GetEnrollmentByIdQuery(id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudentId(Guid studentId)
        {
            var result = await Mediator.Send(new GetEnrollmentsByStudentQuery(studentId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("classroom/{classRoomId}")]
        public async Task<IActionResult> GetByClassRoomId(Guid classRoomId)
        {
            var result = await Mediator.Send(new GetEnrollmentsByClassRoomQuery(classRoomId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEnrollmentDto createDto)
        {
            var command = new CreateEnrollmentCommand(createDto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEnrollmentDto updateDto)
        {
            var command = new UpdateEnrollmentCommand(id, updateDto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await Mediator.Send(new DeleteEnrollmentCommand(id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
