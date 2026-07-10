using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassRoomController : ControllerBase
    {
        private readonly IClassRoomService _classRoomService;
        private readonly ILogger<ClassRoomController> _logger;

        public ClassRoomController(IClassRoomService classRoomService, ILogger<ClassRoomController> logger)
        {
            _classRoomService = classRoomService;
            _logger = logger;
        }

        // GET: api/ClassRoom
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var classrooms = await _classRoomService.GetAllAsync();
                return Ok(classrooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting all classrooms.");
                return StatusCode(500, "Internal server error while fetching classrooms.");
            }
        }

        // GET: api/ClassRoom/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var classroom = await _classRoomService.GetByIdAsync(id, User);
                if (classroom == null)
                {
                    _logger.LogWarning("Classroom with ID {Id} not found.", id);
                    return NotFound($"Classroom with ID {id} not found.");
                }

                return Ok(classroom);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting classroom with ID {Id}.", id);
                return StatusCode(500, "Internal server error while fetching classroom.");
            }
        }

        // POST: api/ClassRoom
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClassRoomDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdClassroom = await _classRoomService.CreateAsync(dto, User);
                return CreatedAtAction(nameof(GetById), new { id = createdClassroom.Id }, createdClassroom);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error while creating classroom.");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating a new classroom.");
                return StatusCode(500, "Internal server error while creating classroom.");
            }
        }

        // PUT: api/ClassRoom/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClassRoomDto dto)
        {
            try
            {
                if (id == Guid.Empty || dto == null)
                    return BadRequest("Mismatched classroom ID.");

                var updatedClassroom = await _classRoomService.UpdateAsync(id,dto,User);
                if (updatedClassroom == null)
                {
                    _logger.LogWarning("Classroom with ID {Id} not found for update.", id);
                    return NotFound($"Classroom with ID {id} not found.");
                }

                return Ok(updatedClassroom);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating classroom with ID {Id}.", id);
                return StatusCode(500, "Internal server error while updating classroom.");
            }
        }
        [HttpGet("GetByCreatorIdAsync")]
        public async Task<IActionResult> GetClassRoomsWithStudents(Guid classteacherId)
        {
            try
            {
                _logger.LogInformation("Fetching classrooms for ClassTeacherId {ClassTeacherId}", classteacherId);  
                var classrooms = await _classRoomService.GetByCreatorIdAsync(classteacherId, User);
                return Ok(classrooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting classrooms with students.");
                return StatusCode(500, "Internal server error while fetching classrooms with students.");
            }
        }

        // DELETE: api/ClassRoom/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var deleted = await _classRoomService.DeleteAsync(id, User);
                if (!deleted)
                {
                    _logger.LogWarning("Classroom with ID {Id} not found for deletion.", id);
                    return NotFound($"Classroom with ID {id} not found.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting classroom with ID {Id}.", id);
                return StatusCode(500, "Internal server error while deleting classroom.");
            }
        }
    }
}
