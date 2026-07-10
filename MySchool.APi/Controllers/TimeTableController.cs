using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TimeTableController : ControllerBase
    {
        private readonly ITimeTableService _timeTableService;
        private readonly ILogger<TimeTableController> _logger;

        public TimeTableController(ITimeTableService timeTableService, ILogger<TimeTableController> logger)
        {
            _timeTableService = timeTableService;
            _logger = logger;
        }

        // ✅ GET: api/timetable
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Fetching all timetable entries");
                var result = await _timeTableService.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all timetables");
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ GET: api/timetable/{id}
        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _timeTableService.GetByIdAsync(id, User);
                if (result == null)
                    return NotFound($"Timetable not found with ID: {id}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetable by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ POST: api/timetable
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTimeTableDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _timeTableService.CreateAsync(dto, User);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating timetable");
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ PUT: api/timetable/{id}
        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTimeTableDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _timeTableService.UpdateAsync(id, dto, User);
                if (updated == null)
                    return NotFound($"Timetable not found with ID: {id}");

                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating timetable with ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ DELETE: api/timetable/{id}
        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                _logger.LogInformation("Deleting timetable with ID: {Id}", id);
                var success = await _timeTableService.DeleteAsync(id, User);
                if (!success)
                    return NotFound($"Timetable not found with ID: {id}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting timetable with ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ GET: api/timetable/classroom/{classRoomId}
        [HttpGet("classroom/{classRoomId:Guid}")]
        public async Task<IActionResult> GetByClassRoom(Guid classRoomId)
        {
            try
            {
                _logger.LogInformation("Fetching timetables for classroom ID {ClassRoomId}", classRoomId);
                var result = await _timeTableService.GetByClassRoomIdAsync(classRoomId, User);
                if( result == null || !result.Any())
                {
                    _logger.LogWarning("No timetables found for classroom ID: {ClassRoomId}", classRoomId);
                    return NotFound($"No timetables found for classroom ID: {classRoomId}");
                }
                _logger.LogInformation("Found {Count} timetables for classroom ID {ClassRoomId}", result.Count(), classRoomId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetables for classroom {Id}", classRoomId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ GET: api/timetable/teacher/{teacherId}
        [HttpGet("teacher/{teacherId:Guid}")]
        public async Task<IActionResult> GetByTeacher(Guid teacherId)
        {
            try
            {
                _logger.LogInformation("Fetching timetables for teacher ID {TeacherId}", teacherId);
                var result = await _timeTableService.GetByTeacherIdAsync(teacherId, User);
                if (result == null || !result.Any())
                {
                     _logger.LogWarning("No timetables found for teacher ID: {TeacherId}", teacherId);
                     return NotFound($"No timetables found for teacher ID: {teacherId}");
                }               
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetables for teacher {Id}", teacherId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ GET: api/timetable/subject/{subjectId}
        [HttpGet("subject/{subjectId:Guid}")]
        public async Task<IActionResult> GetBySubject(Guid subjectId)
        {
            try
            {
                _logger.LogInformation("Fetching timetables for subject ID {SubjectId}", subjectId);
                var result = await _timeTableService.GetBySubjectIdAsync(subjectId, User);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetables for subject {Id}", subjectId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ✅ GET: api/timetable/day/{dayOfWeek}
        [HttpGet("day/{dayOfWeek}")]
        public async Task<IActionResult> GetByDay(string dayOfWeek)
        {
            try
            {
                if (!Enum.TryParse<DayOfWeek>(dayOfWeek, true, out var day))
                    return BadRequest("Invalid day name. Example: Monday, Tuesday...");
                _logger.LogInformation("Fetching timetables for day {Day}", day);
                var result = await _timeTableService.GetByDayAsync(day, User);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetables for day {Day}", dayOfWeek);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
