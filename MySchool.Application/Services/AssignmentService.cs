using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAssigmentRepository _repository;
        private readonly ILogger<AssignmentService> _logger;
        private readonly IApplicationUserManager _userManager;

        public AssignmentService(IAssigmentRepository repository,
            ILogger<AssignmentService> logger, IApplicationUserManager  userManager)
        {
            _repository = repository;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<AssignmentDto> CreateAsync(CreateAssignmentDto dto, ClaimsPrincipal user)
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

                var entity = new Assigment
                {
                    Title = dto.Title,
                    FilePath = dto.FilePath,
                    Deadline = dto.Deadline,
                    SubjectId = dto.SubjectId,
                    ClassRoomId = dto.ClassRoomId,
                    CreatedById = currentUser.Id,
                    CreatedAt = DateTime.Now
                };

                await _repository.AddAsync(entity);
                _logger.LogInformation("Assignment '{Title}' created successfully.", dto.Title);

                return new AssignmentDto
                {
                    Id = entity.Id,
                    Title = entity.Title,
                    FilePath = entity.FilePath,
                    Deadline = entity.Deadline,
                    SubjectId = entity.SubjectId,
                    ClassRoomId = entity.ClassRoomId,
                    CreatedById = currentUser.Id,
                    IsActive = entity.IsActive,
                    Submissions= new List<AssignmentSubmissionDto>()

                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating assignment.");
                throw;
            }
        }

        public async Task<IEnumerable<AssignmentDto>> GetAllAsync()
        {
            try
            {
                var data = await _repository.GetAllWithIncludesAsync(
                    a => a.CreatedBy,
                    a => a.Submissions,
                    a => a.ClassRoom
                );

                return data.Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Deadline = a.Deadline,
                    ClassRoomId = a.ClassRoomId,
                    SubjectId = a.SubjectId,
                    CreatedById = a.CreatedBy.Id,
                    CreatedByName = a.CreatedBy.UserName,
                    IsActive = a.IsActive,
                    FilePath = a.FilePath,
                    Submissions = a.Submissions.Select(s => new AssignmentSubmissionDto
                    {
                        Id = s.Id,
                        FilePath = s.FilePath,
                        StudentId = s.StudentId,
                        Title = s.Title
                        
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all assignments.");
                throw;
            }
        }

        public async Task<AssignmentDto?> GetByIdAsync(Guid id,ClaimsPrincipal user)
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
                var assignment = await _repository.GetWithDetailsAsync(id);
                if (assignment == null) return null;

                return new AssignmentDto
                {
                    Id = assignment.Id,
                    Title = assignment.Title,
                    Deadline = assignment.Deadline,
                    ClassRoomId = assignment.ClassRoomId,
                    SubjectId = assignment.SubjectId,
                    CreatedById = currentUser.Id,
                    Submissions = assignment.Submissions.Select(s => new AssignmentSubmissionDto
                    {
                        Id = s.Id,
                        FilePath = s.FilePath,
                        StudentId = s.StudentId
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignment with ID {Id}", id);
                throw;
            }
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
                var assignment = await _repository.GetByIdAsync(id);
                if (assignment == null)
                {
                    _logger.LogWarning("Assignment with ID {Id} not found for deletion.", id);
                    return false;
                }

                await _repository.RemoveAsync(assignment);
                _logger.LogInformation("Assignment {Id} deleted.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting assignment {Id}", id);
                return false;
            }
        }

        public async Task<AssignmentDto?> UpdateAsync(Guid id, UpdateAssignmentDto dto,ClaimsPrincipal user)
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
                var assignment = await _repository.GetByIdAsync(id);
                if (assignment == null)
                {
                    _logger.LogWarning("Assignment with ID {Id} not found for update.", id);
                    return null;
                }

                assignment.Title = dto.Title;
                assignment.FilePath = dto.FilePath;
                assignment.Deadline = dto.Deadline;
                assignment.SubjectId = dto.SubjectId;
                assignment.ClassRoomId = dto.ClassRoomId;
                assignment.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(assignment);
                _logger.LogInformation("Assignment {Id} updated.", id);

                return new AssignmentDto
                {
                    Id = assignment.Id,
                    Title = assignment.Title,
                    FilePath = assignment.FilePath,
                    Deadline = assignment.Deadline,
                    SubjectId = assignment.SubjectId,
                    ClassRoomId = assignment.ClassRoomId,
                    CreatedById = currentUser.Id,
                    IsActive = assignment.IsActive,
                    CreatedByName=$"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    Submissions = new List<AssignmentSubmissionDto>()

                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating assignment {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<AssignmentDto>> GetByCreatorIdAsync(Guid teacherId, ClaimsPrincipal user)
        {
            try
            {
                var userEmail = user.FindFirst(ClaimTypes.Email)?.Value;
                if (string.IsNullOrEmpty(userEmail))
                {
                    _logger.LogWarning("User email claim not found.");
                    return Enumerable.Empty<AssignmentDto>();
                }
                var userId = await _userManager.FindByEmailAsync(userEmail);
                var assignments = await _repository.GetByCreatorIdAsync(teacherId,user);

                return assignments.Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Deadline = a.Deadline,
                    SubjectId = a.SubjectId,
                    ClassRoomId = a.ClassRoomId,
                    CreatedById = a.CreatedById
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignments for teacher ID {TeacherId}", teacherId);
                throw;
            }
        }

        public async Task<IEnumerable<AssignmentDto>> GetByClassRoomIdAsync(Guid classRoomId,ClaimsPrincipal user)
        {
            try
            {
                var assignments = await _repository.GetByClassRoomIdAsync(classRoomId, user);

                return assignments.Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Deadline = a.Deadline,
                    SubjectId = a.SubjectId,
                    ClassRoomId = a.ClassRoomId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignments for classroom ID {ClassRoomId}", classRoomId);
                throw;
            }
        }

        public async Task<IEnumerable<AssignmentDto>> GetByDueDateAsync(DateTime dueDate,ClaimsPrincipal user)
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
                var assignments = await _repository.GetByDueDateAsync(dueDate);

                return assignments.Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Deadline = a.Deadline,
                    SubjectId = a.SubjectId,
                    ClassRoomId = a.ClassRoomId,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    CreatedById = currentUser.Id,
                    Submissions = a.Submissions.Select(s => new AssignmentSubmissionDto
                    {
                        Id = s.Id,
                        FilePath = s.FilePath,
                        StudentId = s.StudentId
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignments due by {DueDate}", dueDate);
                throw;
            }
        }

        public async Task<AssignmentDto?> GetWithDetailsAsync(Guid id, ClaimsPrincipal user)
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
                var assignment = await _repository.GetWithDetailsAsync(id);
                if (assignment == null) return null;

                return new AssignmentDto
                {
                    Id = assignment.Id,
                    Title = assignment.Title,
                    FilePath = assignment.FilePath,
                    Deadline = assignment.Deadline,
                    SubjectId = assignment.SubjectId,
                    ClassRoomId = assignment.ClassRoomId,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    Submissions = assignment.Submissions.Select(s => new AssignmentSubmissionDto
                    {
                        Id = s.Id,
                        FilePath = s.FilePath,
                        StudentId = s.StudentId
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching assignment details for ID {Id}", id);
                throw;
            }
        }

       
    }
}
