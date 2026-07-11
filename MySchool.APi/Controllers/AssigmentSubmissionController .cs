using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.AssignmentSubmissions;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin,Teacher,Student")]
    public class AssigmentSubmissionController : BaseController
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CreateAssigmentSubmissionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateAssignmentSubmissionCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("Update/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAssigmentSubmissionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateAssignmentSubmissionCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("Delete/{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteAssignmentSubmissionCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllAssignmentSubmissionsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("GetById/{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAssignmentSubmissionByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("GetAllEntities")]
        public async Task<IActionResult> GetAllEntities()
        {
            var result = await Mediator.Send(new GetAllAssignmentSubmissionsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("AverageGrade/Assignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetAverageByAssignment(Guid assignmentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var average = await Mediator.Send(new GetAssignmentSubmissionAveragesQuery(userId, AssignmentId: assignmentId));
            return Ok(Success(new { assignmentId, average }, BusinessCode.Success));
        }

        [HttpGet("AverageGrade/Student/{studentId:guid}")]
        public async Task<IActionResult> GetAverageByStudent(Guid studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var average = await Mediator.Send(new GetAssignmentSubmissionAveragesQuery(userId, StudentId: studentId));
            return Ok(Success(new { studentId, average }, BusinessCode.Success));
        }

        [HttpGet("AverageGrade/Overall")]
        public async Task<IActionResult> GetOverallAverage()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var average = await Mediator.Send(new GetAssignmentSubmissionAveragesQuery(userId));
            return Ok(Success(new { overallAverage = average }, BusinessCode.Success));
        }

        [HttpGet("Count/Assignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetCountByAssignment(Guid assignmentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await Mediator.Send(new GetAssignmentSubmissionCountsQuery(userId, AssignmentId: assignmentId));
            return Ok(Success(new { assignmentId, count }, BusinessCode.Success));
        }

        [HttpGet("Count/Student/{studentId:guid}")]
        public async Task<IActionResult> GetCountByStudent(Guid studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await Mediator.Send(new GetAssignmentSubmissionCountsQuery(userId, StudentId: studentId));
            return Ok(Success(new { studentId, count }, BusinessCode.Success));
        }

        [HttpGet("Count/Total")]
        public async Task<IActionResult> GetTotalCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await Mediator.Send(new GetAssignmentSubmissionCountsQuery(userId));
            return Ok(Success(new { totalCount = count }, BusinessCode.Success));
        }

        [HttpGet("ByAssignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetByAssignment(Guid assignmentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAssignmentSubmissionsByAssignmentQuery(userId, assignmentId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("ByStudent/{studentId:guid}")]
        public async Task<IActionResult> GetByStudent(Guid studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAssignmentSubmissionsByStudentQuery(userId, studentId));
            return Ok(Success(result, BusinessCode.Success));
        }
    }
}
