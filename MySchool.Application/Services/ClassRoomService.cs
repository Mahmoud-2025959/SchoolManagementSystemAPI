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
    internal class ClassRoomService : IClassRoomService
    {
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IApplicationUserManager _userManager;
        private readonly ILogger<ClassRoomService> _logger;

        public ClassRoomService(IClassRoomRepository classRoomRepository,
            IApplicationUserManager userManager,ILogger<ClassRoomService> logger)
        {
            _classRoomRepository = classRoomRepository;
            _userManager = userManager;
            _logger = logger;
        }
        public async Task<IEnumerable<ClassRoomDto>> GetByCreatorIdAsync(Guid classTeacherId, ClaimsPrincipal user)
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
                var classrooms = await _classRoomRepository.GetByCreatorIdAsync(classTeacherId);
                if (classrooms == null || !classrooms.Any())
                {
                    _logger.LogWarning("No classrooms found for ClassTeacherId {ClassTeacherId}", classTeacherId);
                    return Enumerable.Empty<ClassRoomDto>();
                }
                return classrooms.Select(c => new ClassRoomDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Grade = c.Grade,
                    ClassTeacherId = c.ClassTeacherId,
                    ClassTeacherName = c.ClassTeacher?.User.UserName,
                    Created_at = c.Created_at,
                    Updated_at = c.Updated_at,
                    Students = c.Students?.Select(s => new StudentDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        ClassRoomId = s.ClassRoomId,
                        PhoneNumber = s.PhoneNumber
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting classrooms by creator ID {ClassTeacherId}", classTeacherId);
                throw;
            }
        }

        public async Task<IEnumerable<ClassRoomDto>> GetAllAsync()
        {
            try
            {
                var classrooms = await _classRoomRepository.GetAllWithDetailsAsync();

                return classrooms.Select(c => new ClassRoomDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Grade = c.Grade,
                    ClassTeacherId = c.ClassTeacherId,
                    ClassTeacherName = c.ClassTeacher?.User.UserName,
                    Created_at = c.Created_at,
                    Updated_at = c.Updated_at,
                    Students = c.Students?.Select(s => new StudentDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        ClassRoomId = s.ClassRoomId,
                        PhoneNumber = s.PhoneNumber
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting all classrooms.");
                throw;
            }
        }

        public async Task<ClassRoomDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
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
                var classroom = await _classRoomRepository.GetByIdWithDetailsAsync(id);
                if (classroom == null)
                {
                    _logger.LogWarning("Classroom with ID {Id} not found.", id);
                    return null;
                }

                return new ClassRoomDto
                {
                    Id = classroom.Id,
                    Name = classroom.Name,
                    Grade = classroom.Grade,
                    ClassTeacherId = classroom.ClassTeacherId,
                    ClassTeacherName = classroom.ClassTeacher?.User.UserName,
                    Created_at = classroom.Created_at,
                    Updated_at = classroom.Updated_at,
                    Students = classroom.Students?.Select(s => new StudentDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        ClassRoomId = s.ClassRoomId,
                        PhoneNumber = s.PhoneNumber
                    })
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting classroom by ID {Id}", id);
                throw;
            }
        }

        public async Task<ClassRoomDto> CreateAsync(CreateClassRoomDto dto, ClaimsPrincipal user)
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
                // Prevent duplicate name
                if (await _classRoomRepository.IsNameExistsAsync(dto.Name))
                {
                    _logger.LogWarning("Classroom name '{Name}' already exists.", dto.Name);
                    throw new InvalidOperationException("Classroom name already exists.");
                }

                var classroom = new ClassRoom
                {
                    Name = dto.Name,
                    Grade = dto.Grade,
                    ClassTeacherId = dto.ClassTeacherId,
                    Created_at = DateTime.UtcNow,
                    Updated_at = DateTime.UtcNow
                };

               await _classRoomRepository.AddAsync(classroom); // OR use GenericRepo AddAsync if available
                await _classRoomRepository.SaveChangesAsync();

                _logger.LogInformation("Classroom '{Name}' created successfully.", dto.Name);

                return new ClassRoomDto
                {
                    Id = classroom.Id,
                    Name = classroom.Name,
                    Grade = classroom.Grade,
                    ClassTeacherId = classroom.ClassTeacherId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating classroom '{Name}'.", dto.Name);
                throw;
            }
        }

        public async Task<ClassRoomDto?> UpdateAsync(Guid id, UpdateClassRoomDto dto,ClaimsPrincipal user)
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
                var classroom = await _classRoomRepository.GetByIdWithDetailsAsync(id);
                if (classroom == null)
                {
                    _logger.LogWarning("Classroom with ID {Id} not found for update.",id);
                    return null;
                }

                classroom.Name = dto.Name;
                classroom.Grade = dto.Grade;
                classroom.ClassTeacherId = dto.ClassTeacherId;
                classroom.Updated_at = DateTime.UtcNow;

                await _classRoomRepository.SaveChangesAsync();

                _logger.LogInformation("Classroom with ID {Id} updated successfully.", id);

                return new ClassRoomDto
                {
                    Id = classroom.Id,
                    Name = classroom.Name,
                    Grade = classroom.Grade,
                    ClassTeacherId = classroom.ClassTeacherId,
                    Updated_at = classroom.Updated_at
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating classroom with ID {Id}.", id);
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
                var classroom = await _classRoomRepository.GetByIdWithDetailsAsync(id);
                if (classroom == null)
                {
                    _logger.LogWarning("Classroom with ID {Id} not found for deletion.", id);
                    return false;
                }

                await _classRoomRepository.RemoveAsync(classroom);
                await _classRoomRepository.SaveChangesAsync();

                _logger.LogInformation("Classroom with ID {Id} deleted successfully.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting classroom with ID {Id}.", id);
                return false;
            }
        }
    }
}
