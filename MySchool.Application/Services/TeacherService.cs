using Microsoft.Extensions.Logging;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System.Security.Claims;

namespace MySchool.Application.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly ILogger<TeacherService> _logger;
        private readonly IApplicationUserManager _userManager;

        public TeacherService(
            ITeacherRepository teacherRepository,
            ILogger<TeacherService> logger,
            IApplicationUserManager userManager)
        {
            _teacherRepository = teacherRepository;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<IEnumerable<TeacherDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all teachers.");
            var teachers = await _teacherRepository.GetAllAsync();
            return teachers.Select(MapToDto);
        }

        public async Task<TeacherDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
        {
            _logger.LogInformation("Fetching teacher with Id: {Id}", id);
            var teacher = await _teacherRepository.GetTeacherWithDetailsAsync(id);
            return teacher == null ? null : MapToDto(teacher);
        }

        public async Task<IEnumerable<TeacherDto>> GetByNameAsync(string name, ClaimsPrincipal user)
        {
            _logger.LogInformation("Fetching teachers with name: {Name}", name);
            var teachers = await _teacherRepository.GetTeachersByNameAsync(name);
            return teachers.Select(MapToDto);
        }

        public async Task<TeacherDto?> GetByUserIdAsync(Guid userId)
        {
            _logger.LogInformation("Fetching teacher for UserId: {UserId}", userId);
            var teacher = await _teacherRepository.GetTeacherByUserIdAsync(userId);
            return teacher == null ? null : MapToDto(teacher);
        }

        public async Task<TeacherDto> CreateAsync(CreateTeacherDto dto, ClaimsPrincipal user)
        {
            _logger.LogInformation("Creating teacher: {FullName}", dto.FullName);

            var currentUser = await GetCurrentUserAsync(user);

            var teacher = new Teacher
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                DOB = dto.DOB,
                Gender = dto.Gender,
                Address = dto.Address,
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _teacherRepository.AddAsync(teacher);
            await _teacherRepository.SaveChangesAsync();

            _logger.LogInformation("Teacher created with Id: {Id}", teacher.Id);
            return MapToDto(teacher);
        }

        public async Task<TeacherDto?> UpdateAsync(Guid id, UpdateTeacherDto dto, ClaimsPrincipal user)
        {
            _logger.LogInformation("Updating teacher with Id: {Id}", id);

            var teacher = await _teacherRepository.GetByIdAsync(id);
            if (teacher == null)
            {
                _logger.LogWarning("Teacher with Id {Id} not found.", id);
                return null;
            }

            teacher.FullName = dto.FullName;
            teacher.PhoneNumber = dto.PhoneNumber;
            teacher.Address = dto.Address;
            teacher.UpdatedAt = DateTime.UtcNow;

            await _teacherRepository.UpdateAsync(teacher);
            await _teacherRepository.SaveChangesAsync();

            _logger.LogInformation("Teacher {Id} updated.", id);
            return MapToDto(teacher);
        }

        public async Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user)
        {
            _logger.LogInformation("Deleting teacher with Id: {Id}", id);

            var teacher = await _teacherRepository.GetByIdAsync(id);
            if (teacher == null)
            {
                _logger.LogWarning("Teacher with Id {Id} not found.", id);
                return false;
            }

            await _teacherRepository.RemoveAsync(teacher);
            await _teacherRepository.SaveChangesAsync();

            _logger.LogInformation("Teacher {Id} deleted.", id);
            return true;
        }

        private async Task<ApplicationUser> GetCurrentUserAsync(ClaimsPrincipal user)
        {
            var emailClaim = user.FindFirst(ClaimTypes.Email)
                ?? throw new Exception("User email not found in claims.");

            var currentUser = await _userManager.GetUserByEmailAsync(emailClaim.Value)
                ?? throw new Exception("User not found.");

            return currentUser;
        }

        private static TeacherDto MapToDto(Teacher teacher) => new()
        {
            Id = teacher.Id,
            FullName = teacher.FullName,
            Email = teacher.Email,
            PhoneNumber = teacher.PhoneNumber,
            DOB = teacher.DOB,
            Gender = teacher.Gender,
            Address = teacher.Address,
            UserId = teacher.UserId,
            CreatedByName = teacher.User?.UserName ?? string.Empty
        };
    }
}
