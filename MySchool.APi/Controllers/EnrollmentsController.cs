using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using System.Net;

namespace MySchool.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ILogger<EnrollmentsController> _logger;

        public EnrollmentsController(
            IEnrollmentService enrollmentService,
            ILogger<EnrollmentsController> logger)
        {
            _enrollmentService = enrollmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<Response<IEnumerable<EnrollmentDto>>>> GetAll()
        {
            try
            {
                _logger.LogInformation("Fetching all enrollments");
                var enrollments = await _enrollmentService.GetAllAsync();

                return Response<IEnumerable<EnrollmentDto>>.Success(
                    enrollments,
                    "Enrollments retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all enrollments");
                return Response<IEnumerable<EnrollmentDto>>.Fail(
                    "An error occurred while retrieving enrollments",
                    new List<string> { ex.Message },
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Response<EnrollmentDto>>> GetById(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                {
                    return Response<EnrollmentDto>.Fail(
                        "Invalid enrollment ID",
                        new List<string> { "Enrollment ID cannot be empty" },
                        (int)HttpStatusCode.BadRequest
                    );
                }

                _logger.LogInformation("Fetching enrollment with ID: {EnrollmentId}", id);
                var enrollment = await _enrollmentService.GetByIdAsync(id);

                if (enrollment == null)
                {
                    return Response<EnrollmentDto>.Fail(
                        $"Enrollment with ID {id} not found",
                        (int)HttpStatusCode.NotFound
                    );
                }

                return Response<EnrollmentDto>.Success(
                    enrollment,
                    "Enrollment retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching enrollment with ID: {EnrollmentId}", id);
                return Response<EnrollmentDto>.Fail(
                    "An error occurred while retrieving the enrollment",
                    new List<string> { ex.Message },
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }

        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<Response<IEnumerable<EnrollmentDto>>>> GetByStudentId(Guid studentId)
        {
            try
            {
                if (studentId == Guid.Empty)
                {
                    return Response<IEnumerable<EnrollmentDto>>.Fail(
                        "Invalid student ID",
                        new List<string> { "Student ID cannot be empty" },
                        (int)HttpStatusCode.BadRequest
                    );
                }

                _logger.LogInformation("Fetching enrollments for student ID: {StudentId}", studentId);
                var enrollments = await _enrollmentService.GetByStudentIdAsync(studentId);

                return Response<IEnumerable<EnrollmentDto>>.Success(
                    enrollments,
                    "Student enrollments retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching enrollments for student ID: {StudentId}", studentId);
                return Response<IEnumerable<EnrollmentDto>>.Fail(
                    "An error occurred while retrieving student enrollments",
                    new List<string> { ex.Message },
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }

        [HttpGet("classroom/{classRoomId}")]
        public async Task<ActionResult<Response<IEnumerable<EnrollmentDto>>>> GetByClassRoomId(Guid classRoomId)
        {
            try
            {
                if (classRoomId == Guid.Empty)
                {
                    return Response<IEnumerable<EnrollmentDto>>.Fail(
                        "Invalid classroom ID",
                        new List<string> { "Classroom ID cannot be empty" },
                        (int)HttpStatusCode.BadRequest
                    );
                }

                _logger.LogInformation("Fetching enrollments for classroom ID: {ClassRoomId}", classRoomId);
                var enrollments = await _enrollmentService.GetByClassRoomIdAsync(classRoomId);

                return Response<IEnumerable<EnrollmentDto>>.Success(
                    enrollments,
                    "Classroom enrollments retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching enrollments for classroom ID: {ClassRoomId}", classRoomId);
                return Response<IEnumerable<EnrollmentDto>>.Fail(
                    "An error occurred while retrieving classroom enrollments",
                    new List<string> { ex.Message },
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }

        [HttpPost]
        public async Task<ActionResult<Response<EnrollmentDto>>> Create([FromBody] CreateEnrollmentDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Response<EnrollmentDto>.Fail(
                        "Invalid enrollment data",
                        errors,
                        (int)HttpStatusCode.BadRequest
                    );
                }

                _logger.LogInformation("Creating new enrollment for student {StudentId} in classroom {ClassRoomId}",
                    createDto.StudentId, createDto.ClassRoomId);

                var enrollment = await _enrollmentService.CreateAsync(createDto);

                return Response<EnrollmentDto>.Success(
                    enrollment,
                    "Enrollment created successfully",
                    (int)HttpStatusCode.Created
                );
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation while creating enrollment");
                return Response<EnrollmentDto>.Fail(
                    ex.Message,
                    (int)HttpStatusCode.BadRequest
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating enrollment");
                return Response<EnrollmentDto>.Fail(
                    "An error occurred while creating the enrollment",
                    new List<string> { ex.Message },
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Response<EnrollmentDto>>> Update(Guid id, [FromBody] UpdateEnrollmentDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Response<EnrollmentDto>.Fail(
                        "Invalid enrollment data",
                        errors,
                        (int)HttpStatusCode.BadRequest
                    );
                }

                if (id == Guid.Empty)
                {
                    return Response<EnrollmentDto>.Fail(
                        "Invalid enrollment ID",
                        new List<string> { "Enrollment ID cannot be empty" },
                        (int)HttpStatusCode.BadRequest
                    );
                }

                _logger.LogInformation("Updating enrollment with ID: {EnrollmentId}", id);
                var enrollment = await _enrollmentService.UpdateAsync(id, updateDto);

                return Response<EnrollmentDto>.Success(
                    enrollment,
                    "Enrollment updated successfully"
                );
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Enrollment with ID {EnrollmentId} not found for update", id);
                return Response<EnrollmentDto>.Fail(
                    $"Enrollment with ID {id} not found",
                    (int)HttpStatusCode.NotFound
                );
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation while updating enrollment with ID: {EnrollmentId}", id);
                return Response<EnrollmentDto>.Fail(
                    ex.Message,
                    (int)HttpStatusCode.BadRequest
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating enrollment with ID: {EnrollmentId}", id);
                return Response<EnrollmentDto>.Fail(
                    "An error occurred while updating the enrollment",
                    new List<string> { ex.Message },
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseResult>> Delete(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                {
                    return ResponseResult.Fail(
                        "Invalid enrollment ID",
                        (int)HttpStatusCode.BadRequest
                    );
                }

                _logger.LogInformation("Deleting enrollment with ID: {EnrollmentId}", id);
                var result = await _enrollmentService.DeleteAsync(id);

                if (!result)
                {
                    return ResponseResult.Fail(
                        $"Enrollment with ID {id} not found",
                        (int)HttpStatusCode.NotFound
                    );
                }

                return ResponseResult.Success("Enrollment deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting enrollment with ID: {EnrollmentId}", id);
                return ResponseResult.Fail(
                    "An error occurred while deleting the enrollment",
                    (int)HttpStatusCode.InternalServerError
                );
            }
        }
    }
}