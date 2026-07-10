using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IAnnouncementService _service;
        private readonly ILogger<AnnouncementsController> _logger;

        public AnnouncementsController(IAnnouncementService service,ILogger<AnnouncementsController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnnouncement(Guid id)
        {
            if (id == Guid.Empty)
            {
                _logger.LogWarning("Invalid ID parameter");
                return BadRequest("ID cannot be empty or invalid GUID.");
            }
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for DeleteAnnouncement");
                return BadRequest(ModelState);
            }
            try
            {
                var searsh = await _service.GetByIdAsync(id, User);
                if (searsh == null)
                {
                    _logger.LogInformation($"No announcement with id {id} found for deletion");
                    return NotFound($"No announcement with id {id} found");
                }
                var result = await _service.DeleteAsync(id, User);
                if (!result)
                {
                    _logger.LogInformation($"No announcement with id {id} found for deletion");
                    return NotFound($"No announcement with id {id} found");
                }
                _logger.LogInformation($"Announcement with ID: {id} deleted successfully");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting announcement: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAnnouncements()
        {
            try
            {

                _logger.LogInformation("Fetching all announcements");
                var announcements = await _service.GetAllAsync();
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation("No announcements found");
                    return NotFound("No announcements found");
                }
                _logger.LogInformation($"Found {announcements.Count()} announcements");
                return Ok(announcements);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching announcements: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnnouncementById(Guid id)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetAnnouncementById");
                return BadRequest(ModelState);
            }
            try
            {
                var announcement = await _service.GetByIdAsync(id, User);
                if (announcement == null)
                {
                    _logger.LogInformation($"No announcement with id {id} found");
                    return NotFound($"No announcement with id {id} found");
                }
                _logger.LogInformation($"Announcement with id {id} found");
                return Ok(announcement);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching announcement by id: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet("targetType/{targetType}")]
        public async Task<IActionResult> GetAnnouncementsByTargetType(string targetType)
        {
            if (string.IsNullOrWhiteSpace(targetType))
            {
                _logger.LogWarning("TargetType parameter is null or empty");
                return BadRequest("TargetType parameter is required");
            }
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetAnnouncementsByTargetType");
                return BadRequest(ModelState);
            }
            try
            {
                _logger.LogInformation($"Fetching announcements for target type: {targetType}");
                var announcements = await _service.GetByTargetTypeAsync(targetType, User);
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation($"No announcements found for target type: {targetType}");
                    return NotFound($"No announcements found for target type: {targetType}");
                }
                _logger.LogInformation($"Found {announcements.Count()} announcements for target type: {targetType}");
                return Ok(announcements);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching announcements by target type: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet("createdBy/{createdById}")]
        public async Task<IActionResult> GetAnnouncementsByCreatedBy(Guid createdById)
        {
            if (createdById == Guid.Empty)
            {
                _logger.LogWarning("Invalid createdById parameter");
                return BadRequest("createdById cannot be empty or invalid GUID.");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetAnnouncementsByCreatedBy");
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation($"Fetching announcements created by user ID: {createdById}");
                var announcements = await _service.GetByCreatedByAsync(createdById, User);

                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation($"No announcements found created by user ID: {createdById}");
                    return NotFound($"No announcements found created by user ID: {createdById}");
                }

                _logger.LogInformation($"Found {announcements.Count()} announcements created by user ID: {createdById}");
                return Ok(announcements);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching announcements by createdById: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveAnnouncements()
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetActiveAnnouncements");
                return BadRequest(ModelState);
            }
            try
            {
                _logger.LogInformation("Fetching active announcements");
                var announcements = await _service.GetActiveAsync();
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation("No active announcements found");
                    return NotFound("No active announcements found");
                }
                _logger.LogInformation($"Found {announcements.Count()} active announcements");
                return Ok(announcements);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching active announcements: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet("expired")]
        public async Task<IActionResult> GetExpiredAnnouncements()
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetExpiredAnnouncements");
                return BadRequest(ModelState);
            }
            try
            {
                _logger.LogInformation("Fetching expired announcements");
                var announcements = await _service.GetExpiredAsync();
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation("No expired announcements found");
                    return NotFound("No expired announcements found");
                }
                _logger.LogInformation($"Found {announcements.Count()} expired announcements");
                return Ok(announcements);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching expired announcements: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnnouncement([FromBody] CreateAnnouncementDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateAnnouncement");
                return BadRequest(ModelState);
            }
            try
            {
                var createdAnnouncement = await _service.CreateAsync(dto, User);
                if (createdAnnouncement == null)
                {
                    _logger.LogError("Announcement creation failed");
                    return BadRequest("Failed to create announcement");
                }
                _logger.LogInformation($"Announcement created with ID: {createdAnnouncement.Id}");
                return CreatedAtAction(nameof(GetAnnouncementById), new { id = createdAnnouncement.Id }, createdAnnouncement);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating announcement: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnnouncement(Guid id, [FromBody] UpdateAnnouncementDto dto)
        {
            if (id == Guid.Empty)
            {
                _logger.LogWarning("Invalid ID parameter");
                return BadRequest("ID cannot be empty or invalid GUID.");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateAnnouncement");
                return BadRequest(ModelState);
            }
            try
            {
                var updatedAnnouncement = await _service.UpdateAsync(id,dto, User);
                if (updatedAnnouncement == null)
                {
                    _logger.LogInformation($"No announcement with id {id} found for update");
                    return NotFound($"No announcement with id {id} found");
                }
                _logger.LogInformation($"Announcement with ID: {id} updated successfully");
                return Ok(updatedAnnouncement);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating announcement: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
    }
}
