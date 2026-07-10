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
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class AssigmentSubmissionService : IAssigmentSubmissionService
    {
        private readonly IAssigmentSubmissionRepozaitory _repo;
        private readonly ILogger<AssigmentSubmissionService> _logger;
        private readonly IApplicationUserManager _userManager;

        public AssigmentSubmissionService(
            IAssigmentSubmissionRepozaitory repo,
            ILogger<AssigmentSubmissionService> logger,IApplicationUserManager userManager)
        {
            _repo = repo;
            _logger = logger;
            _userManager = userManager;
        }
        public async Task<GetAssigmentSubmissionDto> AddAsync(CreateAssigmentSubmissionDto dto, ClaimsPrincipal user)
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
                    _logger.LogWarning("User not found while creating announcement.");
                    throw new Exception("User not found.");
                }
                var entity = new AssigmentSubmission
                {
                    AssignmentId = dto.AssignmentId,
                    StudentId = dto.StudentId,
                    Grade = dto.Grade,
                    Comments = dto.Comments,
                    CreatedById = currentUser.Id,
                    CreatedAt = DateTime.UtcNow,
                    
                };
                _logger.LogInformation("Adding new submission for AssignmentId {AssignmentId} by StudentId {StudentId}", dto.AssignmentId, dto.StudentId);

                await _repo.AddAsync(entity);
                var fullEntity = await _repo.GetByIdWithIncludesAsync(entity.Id, s => s.Student, s => s.Assignment);
                if(fullEntity == null)
                {
                    _logger.LogWarning("Failed to retrieve the newly added submission with ID {Id}", entity.Id);
                    throw new Exception("Failed to retrieve the newly added submission.");
                }

                return new GetAssigmentSubmissionDto
                {
                    Id = fullEntity.Id,
                    AssignmentId = fullEntity.AssignmentId,
                    StudentId = fullEntity.StudentId,
                    Grade = fullEntity.Grade,
                    Comments = fullEntity.Comments,
                    CreatedAt = fullEntity.CreatedAt,
                    CreatedBy = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    StudentName = fullEntity.Student?.FullName,
                    AssignmentTitle = fullEntity.Assignment?.Title,
                    SubmittedAt = fullEntity.SubmissionDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new submission");
                throw new ArgumentException();
            }
        }

        public async Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user)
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
                _logger.LogWarning("User not found while creating announcement.");
                throw new Exception("User not found.");
            }
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Submission not found with ID {Id}", id);
                return false;
            }

            await _repo.RemoveAsync(existing);
            return true;
        }

        public async Task<IEnumerable<GetAssigmentSubmissionDto>> GetAllAsync()
        {
            try
            {   
                var Result = await _repo.GetAllWithIncludesAsync( s=>s.Assignment,
                    s=>s.CreatedBy,
                    s =>s.Student);
                if (Result == null || !Result.Any())
                {
                    _logger.LogInformation("No submissions found.");
                    return Enumerable.Empty<GetAssigmentSubmissionDto>();
                }
                return Result.Select(s => new GetAssigmentSubmissionDto
                {
                    Id = s.Id,
                    Grade = s.Grade,
                    StudentId = s.StudentId,
                    StudentName = s.Student?.FullName,
                    AssignmentId = s.AssignmentId,
                    AssignmentTitle = s.Assignment?.Title,
                    SubmittedAt = s.SubmissionDate ?? DateTime.MinValue,
                    Feedback = s.Feedback,
                    FileUrl = s.FilePath,
                    Comments = s.Comments,
                    CreatedAt= s.CreatedAt,                                       
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all submissions");
                throw new ArgumentException();
            }

        }

        public async Task<IEnumerable<AssigmentSubmission>> GetAllSubmissionsAsync()
        {
            try
            {
                var Result = await _repo.GetAllWithIncludesAsync(a=> a.Assignment,
                    a => a.CreatedBy,
                    a => a.Student);
                if (Result == null || !Result.Any())
                {
                    _logger.LogInformation("No submissions found.");
                    return Enumerable.Empty<AssigmentSubmission>();
                }
                return Result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all submissions");
                throw new ArgumentException();
            }
        }

        public async Task<double> GetAverageGradeByAssignmentIdAsync(Guid assignmentId, ClaimsPrincipal user)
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

                var result = await _repo.GetAverageGradeByAssignmentIdAsync(assignmentId);
                if (result <= 0)
                {
                    _logger.LogWarning("No grades found for assignment ID {AssignmentId}", assignmentId);
                    return 0.0;
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching average grade for assignment ID {AssignmentId}", assignmentId);
                throw new Exception($"Failed to calculate average grade for assignment {assignmentId}.", ex);
            }
        }


        public async Task<double> GetAverageGradeByStudentIdAsync(Guid studentId, ClaimsPrincipal user)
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

                var Result = await _repo.GetAverageGradeByStudentIdAsync(studentId);
                if (Result < 0)
                {
                    _logger.LogWarning("Average grade for student ID {StudentId} is negative: {Average}", studentId, Result);
                    return 0.0;
                }
                return Result;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching average grade for student ID {StudentId}", studentId);
                throw new ArgumentException();
            }
        }

        public async Task<GetAssigmentSubmissionDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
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

                var Result = await _repo.GetByIdWithRelationsAsync(id);
                if (Result == null)
                {
                    _logger.LogWarning("Submission not found with ID {Id}", id);
                    return null;
                }
                _logger.LogInformation("Fetched submission with ID {Id}", id);
                return new GetAssigmentSubmissionDto
                {
                    Id = Result.Id,
                    Grade = Result.Grade,
                    StudentId = Result.StudentId,
                    AssignmentId = Result.AssignmentId,
                    SubmittedAt = Result.SubmissionDate ?? DateTime.MinValue,
                    Feedback = Result.Feedback,
                    FileUrl = Result.FilePath,
                    AssignmentTitle = Result.Assignment?.Title,
                    StudentName = Result.Student?.FullName,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching submission with ID {Id}", id);
                throw new ArgumentException();
            }
        }

        public async Task<double> GetOverallAverageGradeAsync()
        {
            try
            {
                var overallAverage = await _repo.GetOverallAverageGradeAsync();
                if (overallAverage < 0)
                {
                    _logger.LogWarning("Overall average grade is negative: {Average}", overallAverage);
                    return 0.0;
                }
                return overallAverage;
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error fetching overall average grade");
                throw new ArgumentException();
            }
        }

        public async Task<int> GetSubmissionCountByAssignmentIdAsync(Guid assignmentId, ClaimsPrincipal user)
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

                var existing = await _repo.GetSubmissionCountByAssignmentIdAsync(assignmentId);
                if(existing.Equals(null))
                {
                    _logger.LogInformation("Submission count for assignment ID {AssignmentId} = {Count}", assignmentId, existing);    
                    return 0;
                }
                return existing;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching submission count for assignment ID {AssignmentId}", assignmentId);
                throw new ArgumentException();
            }
        }

        public async Task<int> GetSubmissionCountByStudentIdAsync(Guid studentId, ClaimsPrincipal user)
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

                var existing = await _repo.GetSubmissionCountByStudentIdAsync(studentId);
                if(existing.Equals(null))
                {
                    _logger.LogInformation("Submission count for student ID {StudentId} = {Count}", studentId, existing);    
                    return 0;
                }
                return existing;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching submission count for student ID {StudentId}", studentId);
                throw new ArgumentException();  
            }
        }

        public async Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByAssignmentIdAsync(Guid assignmentId, ClaimsPrincipal user)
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

                var submissions = await _repo.GetSubmissionsByAssignmentIdAsync(assignmentId);
                if (submissions == null || !submissions.Any())
                {
                    _logger.LogInformation("No submissions found for assignment ID {AssignmentId}", assignmentId);
                    return Enumerable.Empty<AssigmentSubmission>();
                }
                return submissions;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching submissions for assignment ID {AssignmentId}", assignmentId);
                throw new ArgumentException();
            }
        }

        public async Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByStudentIdAsync(Guid studentId, ClaimsPrincipal user)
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

                var submissions = await _repo.GetSubmissionsByStudentIdAsync(studentId);
                if (submissions == null || !submissions.Any())
                {
                    _logger.LogInformation("No submissions found for student ID {StudentId}", studentId);
                    return Enumerable.Empty<AssigmentSubmission>();
                }
                return submissions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching submissions for student ID {StudentId}", studentId);
                throw new ArgumentException();
            }
        }

        public async Task<int> GetTotalSubmissionCountAsync()
        {
            try
            {
                var submissionCount = await _repo.GetTotalSubmissionCountAsync();
                if(submissionCount < 0)
                {
                    _logger.LogWarning("Total submission count is negative: {Count}", submissionCount);
                    return 0;
                }
                return submissionCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total submission count");
                throw new ArgumentException();
            }
        }

        public async Task<GetAssigmentSubmissionDto?> UpdateAsync(Guid id, UpdateAssigmentSubmissionDto dto,ClaimsPrincipal user)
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
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning("Submission not found with ID {Id}", id);
                    return null;
                }

                existing.AssignmentId = id;
                existing.Grade = dto.Grade;
                existing.FilePath = dto.FileUrl;
                existing.SubmissionDate = DateTime.UtcNow;
                existing.Feedback = dto.Feedback;


                await _repo.UpdateAsync(existing);

                return new GetAssigmentSubmissionDto
                {
                    Id = id,
                    Grade = existing.Grade,
                    StudentId = existing.StudentId,
                    AssignmentId = existing.AssignmentId,
                    SubmittedAt = existing.SubmissionDate ?? DateTime.MinValue,
                    Feedback = existing.Feedback,
                    FileUrl = existing.FilePath,
                    AssignmentTitle = existing.Assignment?.Title,
                    StudentName = existing.Student?.FullName,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating submission with ID {Id}", id);
                throw new ArgumentException();
            }
        }
    }
}
