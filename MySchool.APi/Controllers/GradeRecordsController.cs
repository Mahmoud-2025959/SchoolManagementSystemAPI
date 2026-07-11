using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.GradeRecords;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class GradeRecordsController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllGradeRecordsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetGradeRecordByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGradeRecordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateGradeRecordCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGradeRecordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateGradeRecordCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteGradeRecordCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }

        [HttpGet("ByStudent/{studentId}")]
        public async Task<IActionResult> GetByStudentId(Guid studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetGradeRecordsByStudentQuery(userId, studentId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("BySubject/{subjectId}")]
        public async Task<IActionResult> GetBySubjectId(Guid subjectId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetGradeRecordsBySubjectQuery(userId, subjectId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("ByGrade/{gradeId}")]
        public async Task<IActionResult> GetByGradeId(Guid gradeId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetGradeRecordsByGradeQuery(userId, gradeId));
            return Ok(Success(result, BusinessCode.Success));
        }
    }
}
