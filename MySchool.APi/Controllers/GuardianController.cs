using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class GuardianController : ControllerBase
    {
        private readonly IGuardianService _service;
        private readonly ILogger<GuardianController> _logger;

        public GuardianController(IGuardianService service, ILogger<GuardianController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ------------------------------------------
        // CREATE
        // ------------------------------------------
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateGuardianDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid create guardian request");
                    return BadRequest(ModelState);
                }

                var result = await _service.CreateAsync(dto, User);

                if (result == null)
                    return BadRequest("Failed to create Guardian");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating guardian");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------------------------------
        // GET BY ID
        // ------------------------------------------
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id, User);

                if (result == null)
                {
                    _logger.LogWarning("Guardian not found: {Id}", id);
                    return NotFound("Guardian not found");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching guardian by id");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------------------------------
        // GET GUARDIANS BY STUDENT
        // ------------------------------------------
        [HttpGet("student/{studentId:guid}")]
        public async Task<IActionResult> GetByStudentId(Guid studentId)
        {
            try
            {
                var result = await _service.GetByStudentIdAsync(studentId, User);

                if (!result.Any())
                {
                    return NotFound("No guardians found for this student");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching guardians for student");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------------------------------
        // GET BY GUARDIAN USER ID (ALL STUDENTS)
        // ------------------------------------------
        [HttpGet("guardian-user/{guardianUserId:guid}")]
        public async Task<IActionResult> GetByGuardianUserId(Guid guardianUserId)
        {
            try
            {
                var result = await _service.GetByGuardianUserIdAsync(guardianUserId);

                if (result == null)
                    return NotFound("No students assigned to this guardian");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching guardian-user data");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------------------------------
        // UPDATE
        // ------------------------------------------
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGuardianDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid update guardian request");
                    return BadRequest(ModelState);
                }

                var success = await _service.UpdateAsync(id, dto, User);

                if (!success)
                    return NotFound("Guardian not found");

                return Ok("Guardian updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating guardian");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------------------------------
        // DELETE
        // ------------------------------------------
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var success = await _service.DeleteAsync(id, User);

                if (!success)
                    return NotFound("Guardian not found");

                return Ok("Guardian deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting guardian");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
