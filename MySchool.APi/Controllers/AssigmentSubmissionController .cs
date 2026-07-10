using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using System;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AssigmentSubmissionController : ControllerBase
    {
        private readonly IAssigmentSubmissionService _service;
        private readonly ILogger<AssigmentSubmissionController> _logger;

        public AssigmentSubmissionController(
            IAssigmentSubmissionService service,
            ILogger<AssigmentSubmissionController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ✅ Add a new submission
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CreateAssigmentSubmissionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto, User);
            _logger.LogInformation("New submission added with ID {Id}", result.Id);
            return Ok(result);
        }

        // ✅ Update submission
        [HttpPut("Update/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAssigmentSubmissionDto dto)
        {
            if (id == Guid.Empty)
            { 
                _logger.LogWarning("Mismatched submission ID in update request: {Id} ", id);
                return BadRequest("Mismatched submission ID");
            }
            _logger.LogInformation("Updating submission with ID {Id}", id);
            var result = await _service.UpdateAsync(id,dto,User);
            if (result == null)
            {
                _logger.LogWarning("No submission found with ID {Id} for update", id);
                return NotFound($"No submission found with ID {id}");
            }

            return Ok(result);
        }

        // ✅ Delete submission
        [HttpDelete("Delete/{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id, User);
            if (!success)
                return NotFound($"No submission found with ID {id}");

            return Ok($"Submission with ID {id} deleted successfully.");
        }

        // ✅ Get all submissions
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // ✅ Get submission by ID
        [HttpGet("GetById/{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id, User);
            if (result == null)
                return NotFound($"No submission found with ID {id}");

            return Ok(result);
        }

        // ✅ Get all (raw entities)
        [HttpGet("GetAllEntities")]
        public async Task<IActionResult> GetAllEntities()
        {
            var result = await _service.GetAllSubmissionsAsync();
            return Ok(result);
        }

        // ✅ Get average grade by assignment ID
        [HttpGet("AverageGrade/Assignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetAverageByAssignment(Guid assignmentId)
        {
            var average = await _service.GetAverageGradeByAssignmentIdAsync(assignmentId, User);
            return Ok(new { assignmentId, average });
        }

        // ✅ Get average grade by student ID
        [HttpGet("AverageGrade/Student/{studentId:guid}")]
        public async Task<IActionResult> GetAverageByStudent(Guid studentId)
        {
            var average = await _service.GetAverageGradeByStudentIdAsync(studentId,User);
            return Ok(new { studentId, average });
        }

        // ✅ Get overall average grade
        [HttpGet("AverageGrade/Overall")]
        public async Task<IActionResult> GetOverallAverage()
        {
            var average = await _service.GetOverallAverageGradeAsync();
            return Ok(new { overallAverage = average });
        }

        // ✅ Get submission count by assignment ID
        [HttpGet("Count/Assignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetCountByAssignment(Guid assignmentId)
        {
            var count = await _service.GetSubmissionCountByAssignmentIdAsync(assignmentId,User);
            return Ok(new { assignmentId, count });
        }

        // ✅ Get submission count by student ID
        [HttpGet("Count/Student/{studentId:guid}")]
        public async Task<IActionResult> GetCountByStudent(Guid studentId)
        {
            var count = await _service.GetSubmissionCountByStudentIdAsync(studentId, User);
            return Ok(new { studentId, count });
        }

        // ✅ Get total submission count
        [HttpGet("Count/Total")]
        public async Task<IActionResult> GetTotalCount()
        {
            var count = await _service.GetTotalSubmissionCountAsync();
            return Ok(new { totalCount = count });
        }

        // ✅ Get submissions by assignment ID
        [HttpGet("ByAssignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetByAssignment(Guid assignmentId)
        {
            var result = await _service.GetSubmissionsByAssignmentIdAsync(assignmentId, User);
            return Ok(result);
        }

        // ✅ Get submissions by student ID
        [HttpGet("ByStudent/{studentId:guid}")]
        public async Task<IActionResult> GetByStudent(Guid studentId)
        {
            var result = await _service.GetSubmissionsByStudentIdAsync(studentId, User);
            return Ok(result);
        }
    }
}
