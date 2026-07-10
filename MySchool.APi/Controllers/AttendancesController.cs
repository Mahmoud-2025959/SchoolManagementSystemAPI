using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendancesController : ControllerBase
    {
        private readonly IAttendanceService _service;
        private readonly ILogger<AttendancesController> _logger;

        public AttendancesController(IAttendanceService service, ILogger<AttendancesController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpGet("{studentId}")]
        public async Task<IActionResult> GetAttendancesByStudentId(Guid studentId)
        {
            try
            {
                _logger.LogInformation($"Retrieving attendance records for student ID {studentId}.");
                var attendances = await _service.GetByStudentIdAsync(studentId, User);
                if (attendances == null || !attendances.Any())
                {
                    return NotFound($"No attendance records found for student ID {studentId}.");
                }
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving attendance records for student ID {studentId}.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("/ClassRoom/{classRoomId}")]
        public async Task<IActionResult> GetAttendancesByClassRoomId(Guid classRoomId)
        {
            try
            {
                _logger.LogInformation($"Retrieving attendance records for classroom ID {classRoomId}.");
                var attendances = await _service.GetByClassRoomIdAsync(classRoomId,User);
                if (attendances == null || !attendances.Any())
                {
                    return NotFound($"No attendance records found for classroom ID {classRoomId}.");
                }
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving attendance records for classroom ID {classRoomId}.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("dateRange")]
        public async Task<IActionResult> GetAttendancesByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] Guid? classRoomId = null)
        {
            try
            {
                _logger.LogInformation($"Retrieving attendance records from {from} to {to} for classroom ID {classRoomId}.");
                var attendances = await _service.GetByDateRangeAsync(from, to,User, classRoomId);
                if (attendances == null || !attendances.Any())
                {
                    return NotFound($"No attendance records found from {from} to {to} for classroom ID {classRoomId}.");
                }
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving attendance records from {from} to {to} for classroom ID {classRoomId}.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("count/student/{studentId}")]
        public async Task<IActionResult> GetAttendanceCountByStudentId(Guid studentId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            try
            {
                _logger.LogInformation($"Retrieving attendance count for student ID {studentId} from {from} to {to}.");
                var count = await _service.GetAttendanceCountByStudentIdAsync(studentId, User,from, to);
                return Ok(new { StudentId = studentId, AttendanceCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving attendance count for student ID {studentId} from {from} to {to}.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("count/classroom/{classRoomId}")]
        public async Task<IActionResult> GetAttendanceCountByClassRoomId(Guid classRoomId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            try
            {
                _logger.LogInformation($"Retrieving attendance count for classroom ID {classRoomId} from {from} to {to}.");
                var count = await _service.GetAttendanceCountByClassRoomIdAsync(classRoomId, User,from, to);
                return Ok(new { ClassRoomId = classRoomId, AttendanceCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving attendance count for classroom ID {classRoomId} from {from} to {to}.");
                return StatusCode(500, "Internal server error");
            }

        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllAttendances()
        {
            try
            {
                _logger.LogInformation("Retrieving all attendance records.");
                var attendances = await _service.GetAllAsync();
                if (attendances == null || !attendances.Any())
                {
                    return NotFound("No attendance records found.");
                }
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving all attendance records.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetAttendanceById(Guid id)
        {
            try
            {
                _logger.LogInformation($"Retrieving attendance record with ID {id}.");
                var attendance = await _service.GetByIdAsync(id, User);
                if (attendance == null)
                {
                    return NotFound($"No attendance record found with ID {id}.");
                }
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving attendance record with ID {id}.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddAttendance([FromBody] CreateAttendanceDto dto)
        {
            try
            {
                _logger.LogInformation("Adding a new attendance record.");
                var createdAttendance = await _service.AddAsync(dto, User);
                return CreatedAtAction(nameof(GetAttendanceById), new { id = createdAttendance.Id }, createdAttendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a new attendance record.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPut("studentID/{id}")]
        public async Task<IActionResult> UpdateAttendance(Guid id, [FromBody] UpdateAttendanceDto dto)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID in URL does not match ID in body.");
            }

            try
            {
                var student = await _service.GetByIdAsync(id,User);
                if (student == null  &&student.Id != id )
                {
                    _logger.LogWarning($"No attendance record found with ID {id}.");
                    return NotFound($"No attendance record found with ID {id}.");
                }
                _logger.LogInformation($"Updating attendance record with ID {id}.");
                student.Id = id;
                student.Note = dto.Note ?? student.Note;
                student.ClassRoomId = dto.ClassRoomId ?? student.ClassRoomId;
                student.StudentId = dto.StudentId ?? student.StudentId;
                student.CreatedAt = DateTime.UtcNow;
                student.CreatedById = dto.CreatedById; // Assuming the updater's ID is passed in dto.Id for simplicity
                student.StudentName = student.StudentName; // Keep existing name
                student.ClassRoomName = student.ClassRoomName; // Keep existing classroom name


                var updatedAttendance = await _service.UpdateAsync(id, dto,User);
                if (updatedAttendance == null)
                {
                    _logger.LogWarning($"No attendance record found with ID {id} during update.");
                    return NotFound($"No attendance record found with ID {id}.");
                }
                return Ok(updatedAttendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating attendance record with ID {id}.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpDelete("studentID/{id}")]
        public async Task<IActionResult> DeleteAttendance(Guid id)
        {
            try
            {
                var existingAttendance = await _service.GetByIdAsync(id, User);
                if (existingAttendance == null)
                {
                    _logger.LogWarning($"No attendance record found with ID {id}.");
                    return NotFound($"No attendance record found with ID {id}.");
                }
                _logger.LogInformation($"Deleting attendance record with ID {id}.");
                var result = await _service.DeleteAsync(id, User);
                if (!result)
                {
                    _logger.LogWarning($"Failed to delete attendance record with ID {id}.");
                    return StatusCode(500, "Failed to delete the attendance record.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting attendance record with ID {id}.");
                return StatusCode(500, "Internal server error");
            }
        }

    }
}
