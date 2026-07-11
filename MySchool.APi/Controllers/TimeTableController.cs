using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.TimeTable;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class TimeTableController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllTimeTablesQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetTimeTableByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTimeTableDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateTimeTableCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTimeTableDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateTimeTableCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteTimeTableCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }

        [HttpGet("classroom/{classRoomId:Guid}")]
        public async Task<IActionResult> GetByClassRoom(Guid classRoomId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetTimeTableByClassRoomQuery(userId, classRoomId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("teacher/{teacherId:Guid}")]
        public async Task<IActionResult> GetByTeacher(Guid teacherId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetTimeTableByTeacherQuery(userId, teacherId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("subject/{subjectId:Guid}")]
        public async Task<IActionResult> GetBySubject(Guid subjectId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetTimeTableBySubjectQuery(userId, subjectId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("day/{dayOfWeek}")]
        public async Task<IActionResult> GetByDay(string dayOfWeek)
        {
            if (!Enum.TryParse<DayOfWeek>(dayOfWeek, true, out var day))
                return BadRequest("Invalid day name. Example: Monday, Tuesday...");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetTimeTableByDayQuery(userId, day));
            return Ok(Success(result, BusinessCode.Success));
        }
    }
}
