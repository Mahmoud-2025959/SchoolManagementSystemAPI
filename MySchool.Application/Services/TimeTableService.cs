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
    public class TimeTableService : ITimeTableService
    {
        private readonly ITimeTableRepository _service;
        private readonly ILogger<TimeTableService> _logger;
        private readonly IApplicationUserManager _userManager;

        public TimeTableService(ITimeTableRepository Service, ILogger<TimeTableService> logger,IApplicationUserManager userManager)
        {
            _service = Service;
            _logger = logger;
            _userManager = userManager;
        }
        public async Task<GetTimeTableDto> CreateAsync(CreateTimeTableDto dto, ClaimsPrincipal user)
        {
            if(dto == null)
            {
                _logger.LogWarning("CreateTimeTableDto is null");
                throw new ArgumentNullException(nameof(dto), "Time table data is null");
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
                _logger.LogInformation("Creating a new timetable entry");
                var newTimetable = new TimeTable 
                { 
                    ClassRoomId = dto.ClassRoomId,
                    SubjectId = dto.SubjectId,
                    Day = dto.Day,
                    StartTime = dto.StartTime,
                    EndTime = dto.EndTime,
                    CreatedById = dto.CreatedById,

                };
                var result = _service.AddAsync(newTimetable);
                await _service.SaveChangesAsync();
                return new GetTimeTableDto
                {
                    Id = newTimetable.Id,
                    ClassRoomId = newTimetable.ClassRoomId,
                    ClassRoomName = newTimetable.ClassRoom.Name,
                    SubjectId = newTimetable.SubjectId,
                    SubjectName = newTimetable.Subject.Name,
                    Day = newTimetable.Day,
                    StartTime = newTimetable.StartTime,
                    EndTime = newTimetable.EndTime,
                    CreatedById = currentUser.Id,
                    TeacherName = newTimetable.CreatedBy != null ? newTimetable.CreatedBy.FullName : "N/A",
                    IsBreak = newTimetable.IsBreak,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()

                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new timetable entry");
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
                _logger.LogInformation("Deleting timetable entry with ID: {Id}", id);
                var timetable = await _service.GetByIdAsync(id);
                if (timetable == null)
                {
                    _logger.LogWarning("Timetable entry not found with ID: {Id}", id);
                    return false;
                }
                await _service.RemoveAsync(timetable);
                await _service.SaveChangesAsync();
                return (true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting timetable entry with ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetTimeTableDto>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all timetable entries");
                var timetables = await _service.GetAllAsync();
                return timetables.Select(t => new GetTimeTableDto
                {
                    Id = t.Id,
                    ClassRoomId = t.ClassRoomId,
                    ClassRoomName = t.ClassRoom.Name,
                    SubjectId = t.SubjectId,
                    SubjectName = t.Subject.Name,
                    Day = t.Day,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    CreatedById = t.CreatedById,
                    TeacherName = t.CreatedBy != null ? t.CreatedBy.FullName : "N/A",
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all timetable entries");
                throw;
            }
        }
        public async Task<GetTimeTableDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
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
                _logger.LogInformation("Fetching timetable by ID: {Id}", id);
                var t = await _service.GetByIdAsync(id);
                if (t == null)
                {
                    _logger.LogWarning("Timetable not found with ID: {Id}", id);
                    return null;
                }

                return new GetTimeTableDto
                {
                    Id = t.Id,
                    ClassRoomId = t.ClassRoomId,
                    ClassRoomName = t.ClassRoom?.Name,
                    SubjectId = t.SubjectId,
                    SubjectName = t.Subject?.Name,
                    Day = t.Day,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    TeacherName = t.CreatedBy?.FullName ?? "N/A",
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    IsBreak = t.IsBreak,
                    CreatedById = currentUser.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetable by ID: {Id}", id);
                throw;
            }
        }
        public async Task<IEnumerable<GetTimeTableDto>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user)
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
                _logger.LogInformation("Fetching timetable entries for ClassRoom ID: {ClassRoomId}", classRoomId);
                var timetables =await _service.GetByClassRoomIdAsync(classRoomId);
                if (timetables == null || !timetables.Any())
                {
                    _logger.LogWarning("No timetable entries found for ClassRoom ID: {ClassRoomId}", classRoomId);
                    return (Enumerable.Empty<GetTimeTableDto>());
                }
                var result = timetables.Select(t => new GetTimeTableDto
                {
                    Id = t.Id,
                    ClassRoomId = t.ClassRoomId,
                    ClassRoomName = t.ClassRoom.Name,
                    SubjectId = t.SubjectId,
                    SubjectName = t.Subject.Name,
                    Day = t.Day,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    CreatedById = currentUser.Id,
                    TeacherName = t.CreatedBy != null ? t.CreatedBy.FullName : "N/A",
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
                    
                });
                return result;
            } catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching timetable entries for ClassRoom ID: {ClassRoomId}", classRoomId);
                throw;
            }
        }

        //public async Task<IEnumerable<GetTimeTableDto>> GetByClassRoomIdAsync(int classRoomId)
        //{
        //    try
        //    {
        //        _logger.LogInformation("Fetching timetable entries for ClassRoom ID: {ClassRoomId}", classRoomId);
        //        var timetables = await _service.GetByClassRoomIdAsync(classRoomId);

        //        if (timetables == null || !timetables.Any())
        //        {
        //            _logger.LogWarning("No timetable entries found for ClassRoom ID: {ClassRoomId}", classRoomId);
        //            return Enumerable.Empty<GetTimeTableDto>();
        //        }

        //        return timetables.Select(t => new GetTimeTableDto
        //        {
        //            Id = t.Id,
        //            ClassRoomId = t.ClassRoomId,
        //            ClassRoomName = t.ClassRoom?.Name,
        //            SubjectId = t.SubjectId,
        //            SubjectName = t.Subject?.Name,
        //            Day = t.Day,
        //            StartTime = t.StartTime,
        //            EndTime = t.EndTime,
        //            CreatedById = t.CreatedById,
        //            TeacherName = t.CreatedBy?.FullName ?? "N/A"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching timetable entries for ClassRoom ID: {ClassRoomId}", classRoomId);
        //        throw;
        //    }
        //}

        // ✅ Get By Day
        public async Task<IEnumerable<GetTimeTableDto>> GetByDayAsync(DayOfWeek day,ClaimsPrincipal user)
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
                _logger.LogInformation("Fetching timetable entries for Day: {Day}", day);
                var timetables = await _service.GetByDayAsync(day);

                return timetables.Select(t => new GetTimeTableDto
                {
                    Id = t.Id,
                    ClassRoomName = t.ClassRoom?.Name,
                    SubjectName = t.Subject?.Name,
                    TeacherName = t.CreatedBy?.FullName ?? "N/A",
                    Day = t.Day,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    IsBreak = t.IsBreak,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    CreatedById = currentUser.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetable entries for Day: {Day}", day);
                throw;
            }
        }

        // ✅ Get By Teacher
        public async Task<IEnumerable<GetTimeTableDto>> GetByTeacherIdAsync(Guid teacherId, ClaimsPrincipal user)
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
                _logger.LogInformation("Fetching timetable entries for Teacher ID: {TeacherId}", teacherId);
                var timetables = await _service.GetByTeacherIdAsync(teacherId);

                return timetables.Select(t => new GetTimeTableDto
                {
                    Id = t.Id,
                    ClassRoomName = t.ClassRoom?.Name,
                    SubjectName = t.Subject?.Name,
                    TeacherName = t.CreatedBy?.FullName ?? "N/A",
                    Day = t.Day,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    IsBreak = t.IsBreak
                    ,CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    CreatedById = currentUser.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetable entries for Teacher ID: {TeacherId}", teacherId);
                throw;
            }
        }

        // ✅ Get By Subject
        public async Task<IEnumerable<GetTimeTableDto>> GetBySubjectIdAsync(Guid subjectId, ClaimsPrincipal user)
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
                _logger.LogInformation("Fetching timetable entries for Subject ID: {SubjectId}", subjectId);
                var timetables = await _service.GetBySubjectIdAsync(subjectId);

                return timetables.Select(t => new GetTimeTableDto
                {
                    Id = t.Id,
                    ClassRoomName = t.ClassRoom?.Name,
                    SubjectName = t.Subject?.Name,
                    TeacherName = t.CreatedBy?.FullName ?? "N/A",
                    Day = t.Day,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    IsBreak = t.IsBreak,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching timetable entries for Subject ID: {SubjectId}", subjectId);
                throw;
            }
        }

        // ✅ Update
        public async Task<GetTimeTableDto?> UpdateAsync(Guid id, UpdateTimeTableDto dto,ClaimsPrincipal user)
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
                _logger.LogInformation("Updating timetable with ID: {Id}", id);
                var timetable = await _service.GetByIdAsync(id);
                if (timetable == null)
                {
                    _logger.LogWarning("Timetable not found with ID: {Id}", id);
                    return null;
                }

                timetable.Day = dto.Day;
                timetable.StartTime = dto.StartTime;
                timetable.EndTime = dto.EndTime;
                timetable.SubjectId = dto.SubjectId;
                timetable.ClassRoomId = dto.ClassRoomId;
                timetable.CreatedById = dto.CreatedById;
                timetable.IsBreak = dto.IsBreak;
                timetable.Updated_at = DateTime.UtcNow;

                await _service.UpdateAsync(timetable);
                await _service.SaveChangesAsync();

                return new GetTimeTableDto
                {
                    Id = timetable.Id,
                    ClassRoomId = timetable.ClassRoomId,
                    SubjectId = timetable.SubjectId,
                    Day = timetable.Day,
                    StartTime = timetable.StartTime,
                    EndTime = timetable.EndTime,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    ClassRoomName = timetable.ClassRoom?.Name,
                    SubjectName = timetable.Subject?.Name,
                    TeacherName = timetable.CreatedBy?.FullName ,
                    IsBreak = timetable.IsBreak,
                    
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating timetable with ID: {Id}", id);
                throw;
            }
        }
    }
}

