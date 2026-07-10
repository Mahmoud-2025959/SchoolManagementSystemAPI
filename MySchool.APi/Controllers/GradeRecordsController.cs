using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeRecordsController : ControllerBase
    {
        private readonly IGradeRecordService _service;
        private readonly ILogger<GradeRecordsController> _logger;

        public GradeRecordsController(IGradeRecordService service, ILogger<GradeRecordsController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Getting all grade records");
                var gradeRecords = await _service.GetAllAsync();
                return Ok(gradeRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all grade records");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                _logger.LogInformation("Getting grade record by ID: {Id}", id);
                var gradeRecord = await _service.GetByIdAsync(id, User);
                if (gradeRecord == null)
                {
                    _logger.LogWarning("Grade record not found with ID: {Id}", id);
                    return NotFound();
                }
                return Ok(gradeRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting grade record by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGradeRecordDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.LogWarning("CreateGradeRecordDto is null");
                    return BadRequest("Grade record data is null");
                }
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for CreateGradeRecordDto");
                    return BadRequest(ModelState);
                }
                _logger.LogInformation("Creating a new grade record");
                var createdGradeRecord = await _service.CreateAsync(dto, User);
                return CreatedAtAction(nameof(GetById), new { id = createdGradeRecord.Id }, createdGradeRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new grade record");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGradeRecordDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.LogWarning("UpdateGradeRecordDto is null");
                    return BadRequest("Grade record data is null");
                }
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for UpdateGradeRecordDto");
                    return BadRequest(ModelState);
                }
                _logger.LogInformation("Updating grade record with ID: {Id}", id);
                var updatedGradeRecord = await _service.UpdateAsync(id, dto, User);
                if (updatedGradeRecord == null)
                {
                    _logger.LogWarning("Grade record not found with ID: {Id}", id);
                    return NotFound();
                }
                return Ok(updatedGradeRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating grade record with ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                _logger.LogInformation("Deleting grade record with ID: {Id}", id);
                var result = await _service.DeleteAsync(id, User);
                if (!result)
                {
                    _logger.LogWarning("Grade record not found with ID: {Id}", id);
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting grade record with ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("ByStudent/{studentId}")]
        public async Task<IActionResult> GetByStudentId(Guid studentId)
        {
            try
            {
                _logger.LogInformation("Getting grade records for student ID: {StudentId}", studentId);
                var gradeRecords = await _service.GetByStudentIdAsync(studentId, User);
                return Ok(gradeRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting grade records for student ID: {StudentId}", studentId);
                return StatusCode(500, "Internal server error");
            }
        } 
        [HttpGet("BySubject/{subjectId}")]
        public async Task<IActionResult> GetBySubjectId(Guid subjectId)
        {
            try
            {
                _logger.LogInformation("Getting grade records for subject ID: {SubjectId}", subjectId);
                var gradeRecords = await _service.GetBySubjectIdAsync(subjectId, User);
                return Ok(gradeRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting grade records for subject ID: {SubjectId}", subjectId);
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("ByGrade/{gradeId}")]
        public async Task<IActionResult> GetByGradeId(Guid gradeId)
        {
            try
            {
                _logger.LogInformation("Getting grade records for grade ID: {GradeId}", gradeId);
                var gradeRecords = await _service.GetByGradeIdAsync(gradeId, User);
                return Ok(gradeRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting grade records for grade ID: {GradeId}", gradeId);
                return StatusCode(500, "Internal server error");
            }
        }

    }
        
}
