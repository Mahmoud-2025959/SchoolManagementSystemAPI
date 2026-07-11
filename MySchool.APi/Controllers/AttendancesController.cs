using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Attendances;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class AttendancesController : BaseController
    {
        [HttpGet("{studentId}")]
        public async Task<IActionResult> GetAttendancesByStudentId(Guid studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAttendanceByStudentQuery(userId, studentId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("/ClassRoom/{classRoomId}")]
        public async Task<IActionResult> GetAttendancesByClassRoomId(Guid classRoomId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAttendanceByClassQuery(userId, classRoomId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("dateRange")]
        public async Task<IActionResult> GetAttendancesByDateRange(
            [FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] Guid? classRoomId = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAttendanceByDateRangeQuery(userId, from, to, classRoomId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("count/student/{studentId}")]
        public async Task<IActionResult> GetAttendanceCountByStudentId(
            Guid studentId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await Mediator.Send(new GetAttendanceCountQuery(userId, StudentId: studentId, From: from, To: to));
            return Ok(Success(new { StudentId = studentId, AttendanceCount = count }, BusinessCode.Success));
        }

        [HttpGet("count/classroom/{classRoomId}")]
        public async Task<IActionResult> GetAttendanceCountByClassRoomId(
            Guid classRoomId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await Mediator.Send(new GetAttendanceCountQuery(userId, ClassRoomId: classRoomId, From: from, To: to));
            return Ok(Success(new { ClassRoomId = classRoomId, AttendanceCount = count }, BusinessCode.Success));
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllAttendances()
        {
            var result = await Mediator.Send(new GetAllAttendancesQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetAttendanceById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAttendanceByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> AddAttendance([FromBody] CreateAttendanceDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateAttendanceCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("studentID/{id}")]
        public async Task<IActionResult> UpdateAttendance(Guid id, [FromBody] UpdateAttendanceDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateAttendanceCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("studentID/{id}")]
        public async Task<IActionResult> DeleteAttendance(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteAttendanceCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
