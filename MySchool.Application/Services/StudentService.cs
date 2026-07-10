using Microsoft.Extensions.Logging;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentService> _logger;
        private readonly IApplicationUserManager _userManager;

        public StudentService(IStudentRepository studentRepository, ILogger<StudentService> logger, IApplicationUserManager userManager)
        {
            _studentRepository = studentRepository;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<StudentDto> CreateAsync(CreateStudentDto dto, ClaimsPrincipal user)
        {
            //var classRoom = await _classRoomRepository.GetByIdAsync(dto.ClassRoomId);
            //if (classRoom == null)
            //{
            //    _logger.LogWarning("ClassRoom with ID {ClassRoomId} not found.", dto.ClassRoomId);
            //    throw new ArgumentException($"Invalid ClassRoomId {dto.ClassRoomId}");
            //}
            var emailClaim = user.FindFirst(ClaimTypes.Email);
            if (emailClaim == null)
            {
                _logger.LogWarning("Email claim not found in the token.");
                throw new Exception("User email not found in claims.");
            }

            var userEmailClaim = emailClaim.Value;
            var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
            if (currentUser == null)
            {
                _logger.LogWarning("User not found while fetching average grade.");
                throw new Exception("User not found.");
            }
            var student = new Student
            {
                Address = dto.Address,
                FullName = dto.FullName,
                ClassRoomId = dto.ClassRoomId,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber,
                AssignmentSubmissions = dto.AssignmentSubmissions.Select(sub => new AssigmentSubmission
                {
                    Title = sub.Title,
                    SubmissionDate = sub.SubmissionDate,
                    Grade = sub.Grade,
                    FilePath = sub.FilePath,
                    AssignmentId = sub.AssignmentId,
                    CreatedById = sub.CreatedById,
                    Created_at = DateTime.UtcNow,
                    Updated_at = DateTime.UtcNow
                }).ToList()
            };

            await _studentRepository.AddAsync(student);

            return new StudentDto
            {
                Id = student.Id,
                Address = student.Address,
                FullName = student.FullName,
                ClassRoomId = student.ClassRoomId,
                Gender = student.Gender,
                PhoneNumber = student.PhoneNumber,
                createdByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                AssignmentSubmissions = student.AssignmentSubmissions.Select(sub => new AssignmentSubmissionDto
                {
                    Id = sub.Id,
                    Title = sub.Title,
                    SubmissionDate = sub.SubmissionDate,
                    Grade = sub.Grade
                }).ToList()
            };
        }

        public async Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user)
        {
            try
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim == null)
                {
                    _logger.LogWarning("Email claim not found in the token.");
                    throw new Exception("User email not found in claims.");
                }

                var userEmailClaim = emailClaim.Value;
                var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while fetching average grade.");
                    throw new Exception("User not found.");
                }
                var student = await _studentRepository.GetByIdAsync(id);
                if (student == null)
                {
                    _logger.LogWarning("Student with ID {Id} not found for deletion.", id);
                    return false;
                }

                await _studentRepository.RemoveAsync(student);
                _logger.LogInformation("Student with ID {Id} deleted successfully.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting student with ID {Id}.", id);
                return false;
            }
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            try
            {
                var students = await _studentRepository.GetAllAsync();
                return students.Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    ClassRoomId = s.ClassRoomId,
                    Gender = s.Gender,
                    Address = s.Address,
                    PhoneNumber = s.PhoneNumber,
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all students.");
                throw;
            }
        }

        public async Task<IEnumerable<StudentDto>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user)
        {
            try
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim == null)
                {
                    _logger.LogWarning("Email claim not found in the token.");
                    throw new Exception("User email not found in claims.");
                }

                var userEmailClaim = emailClaim.Value;
                var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while fetching average grade.");
                    throw new Exception("User not found.");
                }
                var students = await _studentRepository.GetStudentsByClassRoomIdAsync(classRoomId);
                return students.Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    ClassRoomId = s.ClassRoomId,
                    Gender = s.Gender,
                    Address = s.Address,
                    PhoneNumber = s.PhoneNumber,
                    createdByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()

                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching students for ClassRoomId: {ClassRoomId}", classRoomId);
                throw;
            }
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
        {
            try
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim == null)
                {
                    _logger.LogWarning("Email claim not found in the token.");
                    throw new Exception("User email not found in claims.");
                }

                var userEmailClaim = emailClaim.Value;
                var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while fetching average grade.");
                    throw new Exception("User not found.");
                }
                var student = await _studentRepository.GetStudentWithDetailsAsync(id);
                if (student == null) return null;

                return new StudentDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    ClassRoomId = student.ClassRoomId,
                    Gender = student.Gender,
                    Address = student.Address,
                    PhoneNumber = student.PhoneNumber,
                    createdByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),

                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching student with ID {Id}.", id);
                throw;
            }
        }

        public async Task<IEnumerable<StudentDto>> GetByNameAsync(string name   , ClaimsPrincipal user)
        {
            try
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim == null)
                {
                    _logger.LogWarning("Email claim not found in the token.");
                    throw new Exception("User email not found in claims.");
                }

                var userEmailClaim = emailClaim.Value;
                var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while fetching average grade.");
                    throw new Exception("User not found.");
                }
                var students = await _studentRepository.GetStudentsByNameAsync(name);
                return students.Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    ClassRoomId = s.ClassRoomId,
                    Gender = s.Gender,
                    Address = s.Address,
                    PhoneNumber = s.PhoneNumber,
                    createdByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    

                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching students with name containing: {Name}", name);
                throw;
            }
        }

        public async Task<bool> HasUnpaidFeesAsync(Guid studentId, ClaimsPrincipal user)
        {
            try
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim == null)
                {
                    _logger.LogWarning("Email claim not found in the token.");
                    throw new Exception("User email not found in claims.");
                }

                var userEmailClaim = emailClaim.Value;
                var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while fetching average grade.");
                    throw new Exception("User not found.");
                }
                return await _studentRepository.HasUnpaidFeesAsync(studentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking unpaid fees for student with ID {StudentId}.", studentId);
                throw;

            }
        }

        public async Task<StudentDto?> UpdateAsync(Guid Id, UpdateStudentDTO dto, ClaimsPrincipal user)
        {
            try
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim == null)
                {
                    _logger.LogWarning("Email claim not found in the token.");
                    throw new Exception("User email not found in claims.");
                }

                var userEmailClaim = emailClaim.Value;
                var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while fetching average grade.");
                    throw new Exception("User not found.");
                }
                var student = await _studentRepository.GetByIdAsync(Id);
                if (student == null) return null;

                student.FullName = dto.FullName;
                student.ClassRoomId = dto.ClassRoomId;
                student.PhoneNumber = dto.PhoneNumber;

                // Replace Submissions (أو ممكن نعمل Merge لو عايز)
                student.AssignmentSubmissions = dto.AssignmentSubmissions.Select(sub => new AssigmentSubmission
                {
                    Id = sub.Id,  // useful في حالة update
                    Title = sub.Title,
                    SubmissionDate = sub.SubmissionDate,
                    Grade = sub.Grade,
                    StudentId = student.Id
                }).ToList();

                await _studentRepository.UpdateAsync(student);

                _logger.LogInformation("Student {Id} updated successfully", Id);

                return new StudentDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    ClassRoomId = student.ClassRoomId,
                    Gender = student.Gender,
                    Address = student.Address,
                    PhoneNumber = student.PhoneNumber,
                    createdByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    AssignmentSubmissions = student.AssignmentSubmissions.Select(sub => new AssignmentSubmissionDto
                    {
                        Id = sub.Id,
                        Title = sub.Title,
                        SubmissionDate = sub.SubmissionDate,
                        Grade = sub.Grade
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating student with ID {Id}.", Id);
                throw;
            }
        }
    }
}
