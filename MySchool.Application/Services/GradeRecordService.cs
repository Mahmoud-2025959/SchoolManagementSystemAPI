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
    public class GradeRecordService : IGradeRecordService
    {
        private readonly IGradeRecordRepository _repository;
        private readonly ILogger<GradeRecordService> _logger;
        private readonly IStudentRepository _studentRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IApplicationUserManager _userManager;

        public GradeRecordService(IGradeRecordRepository repository,
            ILogger<GradeRecordService> logger,
            IStudentRepository studentRepository,
            ISubjectRepository subjectRepository,
            IApplicationUserManager userManager)
        {
           _repository = repository;
           _logger = logger;
           _studentRepository = studentRepository;
           _subjectRepository = subjectRepository;
           _userManager = userManager;
        }
        public async Task<GetGradeRecordDto> CreateAsync(CreateGradeRecordDto dto,ClaimsPrincipal user)
        {
            if(dto == null)
            {
                _logger.LogWarning("CreateAsync called with null dto");
                throw new ArgumentNullException(nameof(dto), "CreateGradeRecordDto cannot be null");
            }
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
                
                
                _logger.LogInformation("Creating a new grade record for StudentId: {StudentId}, SubjectId: {SubjectId}", dto.StudentId, dto.SubjectId);



                var grade = new GradeRecord
                {
                    StudentId = dto.StudentId,
                    SubjectId = dto.SubjectId,
                    Mark = dto.Mark,
                    IsPass = dto.IsPass,
                    TermNumber = dto.TermNumber,
                    GradeId = dto.GradeId,
                    CreatedById = currentUser.Id,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy =currentUser,

                };
                 await _repository.AddAsync(grade);
                await _repository.SaveChangesAsync();
                _logger.LogInformation("Grade record created successfully with ID: {GradeRecordId}", grade.Id);
                return new GetGradeRecordDto
                {
                    Id = grade.Id,
                    StudentId = grade.StudentId,
                    SubjectId = grade.SubjectId,
                    Mark = grade.Mark,
                    IsPass = grade.IsPass,
                    TermNumber = grade.TermNumber,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating grade record");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id,ClaimsPrincipal user)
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
            var existingRecord = await _repository.GetByIdAsync(id);
            if (existingRecord == null)
            {
                _logger.LogWarning("DeleteAsync: GradeRecord with ID {GradeRecordId} not found", id);
                return false;
            }
            await _repository.RemoveAsync(existingRecord);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("GradeRecord with ID {GradeRecordId} deleted successfully", id);
            return true;
        }

        public Task<IEnumerable<GetGradeRecordDto>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all grade records");
                var records = _repository.GetAllAsync().Result;
                var dtoList = records.Select(grade => new GetGradeRecordDto
                {
                    Id = grade.Id,
                    StudentId = grade.StudentId,
                    SubjectId = grade.SubjectId,
                    Mark = grade.Mark,
                    IsPass = grade.IsPass,
                    TermNumber = grade.TermNumber,
                    StudentName = grade.Student?.FullName,
                    SubjectName = grade.Subject?.Name

                });
                _logger.LogInformation("Fetched {Count} grade records", dtoList.Count());
                return Task.FromResult(dtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all grade records");
                throw;
            }
        }

        public async Task<IEnumerable<GetGradeRecordDto>> GetByGradeIdAsync(Guid gradeId, ClaimsPrincipal user)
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
                var GradeRecords =await _repository.GetByGradeIdAsync(gradeId);
                if(GradeRecords == null)
                {
                    _logger.LogWarning("No grade records found for Grade ID {GradeId}", gradeId);
                    return Enumerable.Empty<GetGradeRecordDto>();
                }
                _logger.LogInformation("Fetched {Count} grade records for Grade ID {GradeId}", GradeRecords.Count(), gradeId);
                return GradeRecords.Select(grade => new GetGradeRecordDto
                {
                    Id = grade.Id,
                    StudentId = grade.StudentId,
                    SubjectId = grade.SubjectId,
                    Mark = grade.Mark,
                    IsPass = grade.IsPass,
                    TermNumber = grade.TermNumber,
                    StudentName = grade.Student?.FullName,
                    SubjectName = grade.Subject?.Name,
                    
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching grade records for Grade ID {GradeId}", gradeId);
                throw;
            }
        }

        public async Task<GetGradeRecordDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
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
                var grade =await _repository.GetByIdAsync(id);
                if (grade == null)
                {
                    _logger.LogWarning("GetByIdAsync: GradeRecord with ID {GradeRecordId} not found", id);
                    return null;
                }
                _logger.LogInformation("Fetched grade record with ID {GradeRecordId}", id);
                return new GetGradeRecordDto
                {
                    Id = grade.Id,
                    StudentId = grade.StudentId,
                    SubjectId = grade.SubjectId,
                    Mark = grade.Mark,
                    IsPass = grade.IsPass,
                    TermNumber = grade.TermNumber,
                    StudentName = grade.Student?.FullName,
                    SubjectName = grade.Subject?.Name,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching grade record with ID {GradeRecordId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetGradeRecordDto>> GetByStudentIdAsync(Guid studentId, ClaimsPrincipal user)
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
                var student =await _studentRepository.GetByIdAsync(studentId);
                if(student == null)
                {
                    _logger.LogWarning("GetByStudentIdAsync: Student with ID {StudentId} not found", studentId);
                    return Enumerable.Empty<GetGradeRecordDto>();
                }
                var gradeRecords = await _repository.GetByStudentIdAsync(studentId);
                if(gradeRecords == null || !gradeRecords.Any())
                {
                    _logger.LogWarning("No grade records found for Student ID {StudentId}", studentId);
                    return Enumerable.Empty<GetGradeRecordDto>();
                }
                _logger.LogInformation("Fetched {Count} grade records for Student ID {StudentId}", gradeRecords.Count(), studentId);
                return gradeRecords.Select(grade => new GetGradeRecordDto
                {
                    Id = grade.Id,
                    StudentId = grade.StudentId,
                    SubjectId = grade.SubjectId,
                    Mark = grade.Mark,
                    IsPass = grade.IsPass,
                    TermNumber = grade.TermNumber,
                    StudentName = grade.Student?.FullName,
                    SubjectName = grade.Subject?.Name,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching grade records for Student ID {StudentId}", studentId);
                throw;
            }
        }

        public async Task<IEnumerable<GetGradeRecordDto>> GetBySubjectIdAsync(Guid subjectId, ClaimsPrincipal user)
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
            var subject = await _subjectRepository.GetByIdAsync(subjectId);
            if(subject == null)
            {
                _logger.LogWarning("GetBySubjectIdAsync: Subject with ID {SubjectId} not found", subjectId);
                return Enumerable.Empty<GetGradeRecordDto>();
            }
            var gradeRecords = await _repository.GetBySubjectIdAsync(subjectId);
            if(gradeRecords == null || !gradeRecords.Any())
            {
                _logger.LogWarning("No grade records found for Subject ID {SubjectId}", subjectId);
                return Enumerable.Empty<GetGradeRecordDto>();
            }
            _logger.LogInformation("Fetched {Count} grade records for Subject ID {SubjectId}", gradeRecords.Count(), subjectId);
            return gradeRecords.Select(grade => new GetGradeRecordDto
            {
                Id = grade.Id,
                StudentId = grade.StudentId,
                SubjectId = grade.SubjectId,
                Mark = grade.Mark,
                IsPass = grade.IsPass,
                TermNumber = grade.TermNumber,
                StudentName = grade.Student?.FullName,
                SubjectName = grade.Subject?.Name,
                CreatedById = currentUser.Id,
                CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
            });
        }

        public async Task<GetGradeRecordDto?> UpdateAsync(Guid id, UpdateGradeRecordDto dto,ClaimsPrincipal user)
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
                var existingRecord = await _repository.GetByIdAsync(id);
                if (existingRecord == null)
                {
                    _logger.LogWarning("UpdateAsync: GradeRecord with ID {GradeRecordId} not found", id);
                    return null;
                }
                existingRecord.Mark = dto.Mark;
                existingRecord.IsPass = dto.IsPass;
                existingRecord.TermNumber = dto.TermNumber;
                existingRecord.GradeId = dto.GradeId;

                await _repository.UpdateAsync(existingRecord);
                await _repository.SaveChangesAsync();
                _logger.LogInformation("GradeRecord with ID {GradeRecordId} updated successfully", id);
                return new GetGradeRecordDto
                {
                    Id = existingRecord.Id,
                    StudentId = existingRecord.StudentId,
                    SubjectId = existingRecord.SubjectId,
                    Mark = existingRecord.Mark,
                    IsPass = existingRecord.IsPass,
                    TermNumber = existingRecord.TermNumber,
                    StudentName = existingRecord.Student?.FullName,
                    SubjectName = existingRecord.Subject?.Name,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating grade record with ID {GradeRecordId}", id);
                throw;
            }
        }
    }
}
