using Microsoft.Extensions.Logging;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System.Security.Claims;

namespace MySchool.Application.Services
{
    public class GuardianService : IGuardianService
    {
        private readonly IGuardianRepository _repo;
        private readonly ILogger<GuardianService> _logger;
        private readonly IApplicationUserManager _userManager;

        public GuardianService(
            IGuardianRepository repo,
            ILogger<GuardianService> logger,
            IApplicationUserManager userManager)
        {
            _repo = repo;
            _logger = logger;
            _userManager = userManager;
        }

        // ---------------- PRIVATE HELPERS ----------------
        private async Task<ApplicationUser> GetCurrentUserAsync(ClaimsPrincipal user)
        {
            var email = user.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
            {
                throw new Exception("Token does not contain email claim.");
            }

            var currentUser = await _userManager.GetUserByEmailAsync(email);

            if (currentUser == null)
            {
                throw new Exception("User not found.");
            }

            return currentUser;
        }

        // -------------------------------------------------------
        // ---------------- CREATE -----------------------------
        // -------------------------------------------------------
        public async Task<GetGuardianDto?> CreateAsync(CreateGuardianDto dto, ClaimsPrincipal user)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync(user);

                var guardian = new Guardian
                {
                    GuardianUserId = dto.GuardianUserId,
                    StudentId = dto.StudentId,
                    IsPrimaryGuardian = dto.IsPrimaryGuardian
                };

                await _repo.AddAsync(guardian);

                return new GetGuardianDto
                {
                    Id = guardian.Id,
                    GuardianUserId = guardian.GuardianUserId,
                    IsPrimaryGuardian = guardian.IsPrimaryGuardian,
                    CreatedAt = guardian.CreatedAt,
                    GuardianName = $"{currentUser.firstname} {currentUser.lastname}",
                    CreatedBy = $"{currentUser.firstname} {currentUser.lastname}",
                    Students = new List<StudentBasicDto>()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating guardian");
                throw;
            }
        }

        // -------------------------------------------------------
        // ---------------- GET BY GUARDIAN USER ----------------
        // -------------------------------------------------------
        public async Task<GetGuardianDto?> GetByGuardianUserIdAsync(Guid guardianUserId)
        {
            try
            {
                var guardians = await _repo.GetGuardiansByUserIdAsync(guardianUserId);

                if (!guardians.Any()) return null;

                var first = guardians.First();

                return new GetGuardianDto
                {
                    Id = first.Id,
                    GuardianUserId = guardianUserId,
                    IsPrimaryGuardian = first.IsPrimaryGuardian,
                    CreatedAt = first.CreatedAt,
                    Students = guardians.Select(g => new StudentBasicDto
                    {
                        Id = g.Student.Id,
                        FullName = g.Student.FullName
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting guardians by user id: {Id}", guardianUserId);
                throw;
            }
        }

        // -------------------------------------------------------
        // ---------------- GET BY ID ----------------------------
        // -------------------------------------------------------
        public async Task<GetGuardianDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync(user);

                var guardian = await _repo.GetGuardianWithStudentAsync(id);
                if (guardian == null)
                {
                    _logger.LogWarning("Guardian not found with ID: {Id}", id);
                    return null;
                }

                return new GetGuardianDto
                {
                    Id = guardian.Id,
                    GuardianUserId = guardian.GuardianUserId,
                    IsPrimaryGuardian = guardian.IsPrimaryGuardian,
                    CreatedAt = guardian.CreatedAt,
                    GuardianName = $"{currentUser.firstname} {currentUser.lastname}",

                    Students = new List<StudentBasicDto>
            {
                new StudentBasicDto
                {
                    Id = guardian.Student.Id,
                    FullName = guardian.Student.FullName
                }
            }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting guardian by id: {Id}", id);
                throw;
            }
        }


        // -------------------------------------------------------
        // ---------------- GET BY STUDENT -----------------------
        // -------------------------------------------------------
        public async Task<IEnumerable<GetGuardianDto>> GetByStudentIdAsync(Guid studentId, ClaimsPrincipal user)
        {
            try
            {
                await GetCurrentUserAsync(user);

                var guardians = await _repo.GetByStudentIdAsync(studentId);

                return guardians.Select(g => new GetGuardianDto
                {
                    Id = g.Id,
                    GuardianUserId = g.GuardianUserId,
                    IsPrimaryGuardian = g.IsPrimaryGuardian,
                    CreatedAt = g.CreatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting guardians for student id: {Id}", studentId);
                throw;
            }
        }

        // -------------------------------------------------------
        // ---------------- UPDATE -------------------------------
        // -------------------------------------------------------
        public async Task<bool> UpdateAsync(Guid id, UpdateGuardianDto dto, ClaimsPrincipal user)
        {
            try
            {
                await GetCurrentUserAsync(user);

                var guardian = await _repo.GetByIdAsync(id);
                if (guardian == null) return false;

                guardian.IsPrimaryGuardian = dto.IsPrimaryGuardian;
                guardian.UpdatedAt = DateTime.UtcNow;

                await _repo.UpdateAsync(guardian);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating guardian id: {Id}", id);
                throw;
            }
        }

        // -------------------------------------------------------
        // ---------------- DELETE -------------------------------
        // -------------------------------------------------------
        public async Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user)
        {
            try
            {
                await GetCurrentUserAsync(user);

                var guardian = await _repo.GetByIdAsync(id);
                if (guardian == null) return false;

                await _repo.RemoveAsync(guardian);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting guardian id: {Id}", id);
                throw;
            }
        }
    }
}
