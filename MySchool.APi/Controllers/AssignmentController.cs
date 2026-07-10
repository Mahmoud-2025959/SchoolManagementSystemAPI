using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _service;
        private readonly ILogger<AssignmentController> _logger;

        public AssignmentController(IAssignmentService service, ILogger<AssignmentController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                if (result == null || !result.Any())
                {
                    _logger.LogWarning("No assignments found.");
                    return NotFound("No assignments found.");
                }
                _logger.LogInformation("Fetched {Count} assignments.", result?.Count() ?? 0);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignments.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id,User);
                if (result == null) 
                {
                    _logger.LogWarning("Assignment with ID {Id} not found.", id);
                    return NotFound();
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignment with ID {Id}.", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssignmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for creating assignment.");
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _service.CreateAsync(dto, User);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating assignment.");
                return StatusCode(500, "Internal server error");
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var assignment = await _service.GetByIdAsync(id,User);
                if (assignment == null)
                {
                    _logger.LogWarning("Assignment with ID {Id} not found for deletion.", id);
                    return NotFound();
                }
                var deleted = await _service.DeleteAsync(assignment.Id,User);
                if (!deleted)
                {
                    _logger.LogWarning("Assignment with ID {Id} not found for deletion.", id);
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting assignment with ID {Id}.", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> update(Guid Id,UpdateAssignmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("Invalid model state for updating assignment with ID {Id}.", Id);
                return BadRequest(ModelState);
            }
            try {           
                var result = await _service.UpdateAsync(Id, dto, User);
                if (result == null)
                {
                    _logger.LogWarning("Assignment with ID {Id} not found for update.", Id);
                    return NotFound();
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating assignment with ID {Id}.", Id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
