using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class StudentController : ControllerBase
        {
            private readonly IStudentService _studentService;
            private readonly ILogger<StudentController> _logger;

            public StudentController(IStudentService studentService, ILogger<StudentController> logger)
            {
                _studentService = studentService;
                _logger = logger;
            }

            [HttpGet]   
            public async Task<IActionResult> GetAll()
            {
                try
                {
                    var students = await _studentService.GetAllAsync();
                    _logger.LogInformation("Fetched {Count} students", students.Count());   
                    return Ok(students);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while fetching all students.");
                    return StatusCode(500, "An error occurred while fetching students.");
                }
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(Guid id)
            {
                try
                {
                    var student = await _studentService.GetByIdAsync(id, User);
                    if (student == null) 
                    {
                        _logger.LogWarning("Student with ID {Id} not found.", id);
                        return NotFound($"Student with ID {id} not found.");
                    }
                    return Ok(student);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while fetching student with ID {Id}", id);
                    return StatusCode(500, "An error occurred while fetching the student.");
                }
            }

            [HttpGet("ByClassRoom/{classRoomId}")]
            public async Task<IActionResult> GetByClassRoom(Guid classRoomId)
            {
                try
                {
                    var students = await _studentService.GetByClassRoomIdAsync(classRoomId, User);
                    _logger.LogInformation("Fetched {Count} students for ClassRoomId {ClassRoomId}", students.Count(), classRoomId);
                return Ok(students);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while fetching students for ClassRoomId {ClassRoomId}", classRoomId);
                    return StatusCode(500, "An error occurred while fetching students by class room.");
                }
            }

            [HttpGet("ByName/{name}")]
            public async Task<IActionResult> GetByName(string name)
            {
                try
                {
                    var students = await _studentService.GetByNameAsync(name, User);
                    _logger.LogInformation("Fetched {Count} students with name {Name}", students.Count(), name);
                return Ok(students);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while fetching students with name {Name}", name);
                    return StatusCode(500, "An error occurred while fetching students by name.");
                }
            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
            {
                try
                {
                    var student = await _studentService.CreateAsync(dto, User);
                    _logger.LogInformation("Created new student with ID {Id}", student.Id);
                return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while creating a new student.");
                    return StatusCode(500, "An error occurred while creating the student.");
                }
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentDTO dto)
            {
                try
                {
                    if (id == Guid.Empty) 
                    {
                        _logger.LogWarning("ID mismatch: URL ID {UrlId} does not match payload", id);    
                        return BadRequest("ID mismatch between URL and payload.");
                    }
                    var updatedStudent = await _studentService.UpdateAsync(id, dto, User);
                    if (updatedStudent == null) return NotFound($"Student with ID {id} not found.");

                    return Ok(updatedStudent);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while updating student with ID {Id}", id);
                    return StatusCode(500, "An error occurred while updating the student.");
                }
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(Guid id)
            {
                try
                {
                    var deleted = await _studentService.DeleteAsync(id, User);
                    if (!deleted)  
                    {
                    _logger.LogWarning("Student with ID {Id} not found for deletion.", id);
                    return NotFound($"Student with ID {id} not found.");
                    }                   
                    return NoContent();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while deleting student with ID {Id}", id);
                    return StatusCode(500, "An error occurred while deleting the student.");
                }
            }

            [HttpGet("{id}/HasUnpaidFees")]
            public async Task<IActionResult> HasUnpaidFees(Guid id)
            {
                try
                {
                    var hasUnpaidFees = await _studentService.HasUnpaidFeesAsync(id, User);
                    _logger.LogInformation("Checked unpaid fees for student with ID {Id}: {HasUnpaidFees}", id, hasUnpaidFees);
                    return Ok(new { StudentId = id, HasUnpaidFees = hasUnpaidFees });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while checking unpaid fees for student with ID {Id}", id);
                    return StatusCode(500, "An error occurred while checking unpaid fees.");
                }
            }
        }
}
