using MathNet.Numerics.Statistics.Mcmc;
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

    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;
        private readonly ILogger<AttendanceService> _logger;
        private readonly IApplicationUserManager _userManager;

        public AttendanceService(IAttendanceRepository repo,
            ILogger<AttendanceService> logger,IApplicationUserManager userManager)
        {
            _repo = repo;
            _logger = logger;
            _userManager = userManager;
        }
        public async Task<GetAttendanceDto> AddAsync(CreateAttendanceDto dto, ClaimsPrincipal user)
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
                var entity = new Attendance
                {
                    Created_at = DateTime.UtcNow,
                    ClassRoomId = dto.ClassRoomId,
                    StudentId = dto.StudentId,
                    CreatedById = currentUser.Id,
                    Note = dto.Note,
                };

                await _repo.AddAsync(entity);
                await _repo.SaveChangesAsync();

                _logger.LogInformation("Attendance created (Id: {Id}) for Student {StudentId} in ClassRoom {ClassRoomId}", entity.Id, entity.StudentId, entity.ClassRoomId);

                // Map to DTO (manual)
                var result = new GetAttendanceDto
                {
                    Id = entity.Id,
                    CreatedAt = entity.Created_at,
                    ClassRoomId = entity.ClassRoomId,
                    ClassRoomName = entity.ClassRoom?.Name,
                    StudentId = entity.StudentId,
                    StudentName = entity.Student?.FullName,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname} ".Trim(),
                    Note = entity.Note,

                };

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating attendance record");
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
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning("Attempt to delete non-existing attendance id {Id}", id);
                    return false;
                }

                await _repo.RemoveAsync(existing);
                await _repo.SaveChangesAsync();

                _logger.LogInformation("Attendance id {Id} removed", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting attendance id {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetAttendanceDto>> GetAllAsync()
        {
            try
            {
                var list = await _repo.GetAllWithIncludesAsync(x=>x.ClassRoom,x=>x.CreatedBy,
                    x=>x.Student);
                if (list == null || !list.Any()) return Enumerable.Empty<GetAttendanceDto>();

                return list.Select(a => new GetAttendanceDto
                {
                    Id = a.Id,
                    CreatedAt = a.Created_at,
                    ClassRoomId = a.ClassRoomId,
                    ClassRoomName = a.ClassRoom?.Name,
                    StudentId = a.StudentId,
                    StudentName = a.Student?.FullName,
                    CreatedById = a.CreatedById,
                    CreatedByName = a.CreatedBy?.UserName,
                    Note = a.Note,
                    IsPresent = a.IsPresent,
                    AttendanceDate= a.AttendanceDate
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all attendance records");
                throw;
            }
        }

        public async Task<GetAttendanceDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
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
                var a = await _repo.GetByIdWithIncludesAsync(id,x=>x.Student,x=>x.ClassRoom,x=>x.CreatedBy);
                if (a == null) return null;

                return new GetAttendanceDto
                {
                    Id = a.Id,
                    CreatedAt = a.Created_at,
                    ClassRoomId = a.ClassRoomId,
                    ClassRoomName = a.ClassRoom?.Name,
                    StudentId = a.StudentId,
                    StudentName = a.Student?.FullName,
                    CreatedById =currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname} ".Trim(),
                    Note = a.Note,
                    IsPresent = a.IsPresent,
                    AttendanceDate = a.AttendanceDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance id {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetAttendanceDto>> GetByStudentIdAsync(Guid studentId, ClaimsPrincipal user)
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
                var list = await _repo.GetByStudentIdAsync(studentId);
                if (list == null || !list.Any()) return Enumerable.Empty<GetAttendanceDto>();

                return list.Select(a => new GetAttendanceDto
                {
                    Id = a.Id,
                    CreatedAt = a.Created_at,
                    ClassRoomId = a.ClassRoomId,
                    ClassRoomName = a.ClassRoom?.Name,
                    StudentId = a.StudentId,
                    StudentName = a.Student?.FullName,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    Note = a.Note,
                    IsPresent = a.IsPresent,
                    AttendanceDate = a.AttendanceDate
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance for student id {StudentId}", studentId);
                throw;
            }
        }

        public async Task<IEnumerable<GetAttendanceDto>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user)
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
                var list = await _repo.GetByClassRoomIdAsync(classRoomId);
                if (list == null || !list.Any()) return Enumerable.Empty<GetAttendanceDto>();

                return list.Select(a => new GetAttendanceDto
                {
                    Id = a.Id,
                    CreatedAt = a.Created_at,
                    ClassRoomId = a.ClassRoomId,
                    ClassRoomName = a.ClassRoom?.Name,
                    StudentId = a.StudentId,
                    StudentName = a.Student?.FullName,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    Note = a.Note,
                    IsPresent = a.IsPresent,
                    AttendanceDate = a.AttendanceDate
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance for classroom id {ClassRoomId}", classRoomId);
                throw;
            }
        }

        public async Task<IEnumerable<GetAttendanceDto>>
            GetByDateRangeAsync(DateTime from,DateTime to, ClaimsPrincipal user, Guid? classRoomId = null)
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
                var list = await _repo.GetByDateRangeAsync(from, to, classRoomId);
                if (list == null || !list.Any()) return Enumerable.Empty<GetAttendanceDto>();
                _logger.LogInformation("Fetched {Count} attendance records between {From} and {To} for ClassRoomId {ClassRoomId}", list.Count(), from, to, classRoomId);

                return list.Select(a => new GetAttendanceDto
                {
                    Id = a.Id,
                    CreatedAt = a.Created_at,
                    ClassRoomId = a.ClassRoomId,
                    ClassRoomName = a.ClassRoom?.Name,
                    StudentId = a.StudentId,
                    StudentName = a.Student?.FullName,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    Note = a.Note,
                    IsPresent = a.IsPresent,
                    AttendanceDate = a.AttendanceDate
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance between {From} and {To}", from, to);
                throw;
            }
        }

        public async Task<int> GetAttendanceCountByStudentIdAsync(Guid studentId,ClaimsPrincipal user, DateTime? from = null, DateTime? to = null)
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
                var count = await _repo.GetAttendanceCountByStudentIdAsync(studentId, from, to);
                _logger.LogInformation("Attendance count for student {StudentId} is {Count}", studentId, count);
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendance count for student {StudentId}", studentId);
                throw;
            }
        }

        public async Task<int> GetAttendanceCountByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user, DateTime? from = null, DateTime? to = null)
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
                var count = await _repo.GetAttendanceCountByClassRoomIdAsync(classRoomId, from, to);
                _logger.LogInformation("Attendance count for classroom {ClassRoomId} is {Count}", classRoomId, count);
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendance count for classroom {ClassRoomId}", classRoomId);
                throw;
            }
        }

        public async Task<GetAttendanceDto?> UpdateAsync(Guid Id, UpdateAttendanceDto dto,ClaimsPrincipal user)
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
                var existing = await _repo.GetByIdAsync(Id);
                if (existing == null) return null;

                if (dto.ClassRoomId.HasValue) existing.ClassRoomId = dto.ClassRoomId.Value;
                if (dto.StudentId.HasValue) existing.StudentId = dto.StudentId.Value;
                if (!string.IsNullOrEmpty(dto.Note)) existing.Note = dto.Note;

                existing.Created_at = DateTime.UtcNow; // or keep original and set UpdatedAt if you have field

                await _repo.UpdateAsync(existing);
                await _repo.SaveChangesAsync();

                return new GetAttendanceDto
                {
                    Id = existing.Id,
                    CreatedAt = existing.Created_at,
                    ClassRoomId = existing.ClassRoomId,
                    ClassRoomName = existing.ClassRoom?.Name,
                    StudentId = existing.StudentId,
                    StudentName = existing.Student?.FullName,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname} ".Trim(),
                    Note = existing.Note,
                    IsPresent = existing.IsPresent,
                    AttendanceDate = existing.AttendanceDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating attendance id {Id}", Id);
                throw;
            }
        }
    }
}
