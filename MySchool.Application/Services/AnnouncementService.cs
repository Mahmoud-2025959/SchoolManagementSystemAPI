using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
    public class AnnouncementService : IAnnouncementService
    {
        private readonly IUserService _user;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAnnouncementRepository _repo;
        private readonly ILogger<AnnouncementService> _logger;
        private readonly IUserService _userService;

        public AnnouncementService(
            IUserService user,UserManager<ApplicationUser> userManager,IAnnouncementRepository repo, ILogger<AnnouncementService> logger,IUserService userService)
        {
            _user = user;
            _userManager = userManager;
            _repo = repo;
            _logger = logger;
            _userService = userService;
        }

        public async Task<GetAnnouncementDto> CreateAsync(CreateAnnouncementDto dto, ClaimsPrincipal user)
        {
            var emailClaim = user.FindFirst(ClaimTypes.Email);
            if (emailClaim == null)
            {
                _logger.LogWarning("Email claim not found in the token.");
                throw new Exception("User email not found in claims.");
            }

            var userEmailClaim = emailClaim.Value;

            var currentUser = await _userManager.FindByEmailAsync(userEmailClaim);
            if (currentUser == null)
            {
                _logger.LogWarning("User not found while creating announcement.");
                throw new Exception("User not found.");
            }
            var announcement = new Announcement
            {
                Title = dto.Title,
                Content = dto.Content,
                TargetType = dto.TargetType,
                TargetId = dto.TargetId,
                IsActive = dto.IsActive,
                ExpirationDate = dto.ExpirationDate,
                AttachmentUrl = dto.AttachmentUrl,
                AudienceType = dto.AudienceType,
                CreatedById = currentUser.Id,
                Created_at = DateTime.Now,
                Updated_at = DateTime.Now,
                 
            };

            await _repo.AddAsync(announcement);
            //await _repo.SaveChangesAsync();


            return new GetAnnouncementDto
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Content = announcement.Content,
                CreatedById = announcement.CreatedById,
                CreatedByName= $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                Created_at = announcement.Created_at
            };
        }

        public async Task<IEnumerable<GetAnnouncementDto>> GetAllAsync()
        {
            var announcements = await _repo.GetAllAsync();
            var announcementDtos = new List<GetAnnouncementDto>();

            foreach (var announcement in announcements)
            {
                var createdByName = "N/A";

                if (announcement.CreatedById!=Guid.Empty)
                {
                    var user = await _userManager.FindByIdAsync(announcement.CreatedById.ToString());
                    createdByName = user?.UserName ?? user?.Email ?? "N/A";
                }

                announcementDtos.Add(new GetAnnouncementDto
                {
                    Id = announcement.Id,
                    Title = announcement.Title,
                    Content = announcement.Content,
                    TargetType = announcement.TargetType,
                    TargetId = announcement.TargetId,
                    IsActive = announcement.IsActive,
                    ExpirationDate = announcement.ExpirationDate,
                    AttachmentUrl = announcement.AttachmentUrl,
                    AudienceType = announcement.AudienceType,
                    CreatedById = announcement.CreatedById,
                    CreatedByName = createdByName,
                    Created_at = announcement.Created_at
                });
            }

            return announcementDtos;
        }


        public async Task<GetAnnouncementDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
        {
            var emailClaim = user.FindFirst(ClaimTypes.Email);
            if (emailClaim == null)
            {
                _logger.LogWarning("Email claim not found in the token.");
                throw new Exception("User email not found in claims.");
            }

            var userEmailClaim = emailClaim.Value;

            var currentUser = await _userManager.FindByEmailAsync(userEmailClaim);
            if (currentUser == null)
            {
                _logger.LogWarning("User not found while creating announcement.");
                throw new Exception("User not found.");
            }
            var a = await _repo.GetByIdAsync(id);
            if (a == null) return null;

            return new GetAnnouncementDto
            {
                Id = a.Id,
                Title = a.Title,
                Content = a.Content,
                TargetType = a.TargetType,
                TargetId = a.TargetId,
                IsActive = a.IsActive,
                ExpirationDate = a.ExpirationDate,
                AttachmentUrl = a.AttachmentUrl,
                AudienceType = a.AudienceType,
                CreatedById = currentUser.Id,
                CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                Created_at = a.Created_at
            };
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

            var currentUser = await _userManager.FindByEmailAsync(userEmailClaim);
            if (currentUser == null)
            {
                _logger.LogWarning("User not found while creating announcement.");
                throw new Exception("User not found.");
            }
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            await _repo.RemoveAsync(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<GetAnnouncementDto?> UpdateAsync(Guid id, UpdateAnnouncementDto dto, ClaimsPrincipal user)
        {
            // Get current user from claims
            var emailClaim = user.FindFirst(ClaimTypes.Email);
            if (emailClaim == null)
            {
                _logger.LogWarning("Email claim not found in the token.");
                throw new UnauthorizedAccessException("User email not found in claims.");
            }

            var userEmailClaim = emailClaim.Value;
            var currentUser = await _userManager.FindByEmailAsync(userEmailClaim);
            if (currentUser == null)
            {
                _logger.LogWarning("User not found while updating announcement.");
                throw new UnauthorizedAccessException("User not found.");
            }

            // Get the entity to update
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("Announcement with ID {AnnouncementId} not found for update.", id);
                return null;
            }

            // ✅ Optional: Check if user has permission to update this announcement
            // For example, only allow creator or admin to update
            if (!await CanUserUpdateAnnouncement(entity, currentUser, user))
            {
                _logger.LogWarning("User {UserId} does not have permission to update announcement {AnnouncementId}",
                    currentUser.Id, id);
                throw new UnauthorizedAccessException("You don't have permission to update this announcement.");
            }

            // Update fields
            entity.Title = dto.Title ?? entity.Title;
            entity.Content = dto.Content ?? entity.Content;
            entity.IsActive = dto.IsActive ?? entity.IsActive;
            entity.ExpirationDate = dto.ExpirationDate ?? entity.ExpirationDate;
            entity.AttachmentUrl = dto.AttachmentUrl ?? entity.AttachmentUrl;

            // ✅ Set update audit fields correctly
            entity.Updated_at = DateTime.UtcNow; // Use UTC
            entity.Updated_By = currentUser.Id.ToString()   ; // Store user ID, not name

            await _repo.UpdateAsync(entity);
            await _repo.SaveChangesAsync();

            // ✅ Return correct fields - include both creator and updater info
            return new GetAnnouncementDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Content = entity.Content,
                TargetType = entity.TargetType,
                TargetId = entity.TargetId,
                IsActive = entity.IsActive,
                ExpirationDate = entity.ExpirationDate,
                AttachmentUrl = entity.AttachmentUrl,
                AudienceType = entity.AudienceType,

                // Creator information (should remain unchanged)
                CreatedById = entity.CreatedById,
                CreatedByName = entity.CreatedBy?.UserName ?? "N/A", // Load from navigation property
                Created_at = entity.Created_at,

                // ✅ Updater information (new fields you should add to DTO)
                UpdatedById = currentUser.Id,
                UpdatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                Updated_at = entity.Updated_at
            };
        }

        // Optional: Permission check method
        private async Task<bool> CanUserUpdateAnnouncement(Announcement announcement, ApplicationUser currentUser, ClaimsPrincipal user)
        {
            // Option 1: Only creator can update
            if (announcement.CreatedById == currentUser.Id)
                return true;

            // Option 2: Admin can update any announcement
            if (user.IsInRole("Admin"))
                return true;

            // Option 3: Check specific permissions
            var userRoles = await _userManager.GetRolesAsync(currentUser);
            if (userRoles.Contains("Admin") || userRoles.Contains("Moderator"))
                return true;

            return false;
        }
        public async Task<IEnumerable<GetAnnouncementDto>> GetByTargetTypeAsync(string targetType, ClaimsPrincipal user)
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

                var currentUser = await _userManager.FindByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while creating announcement.");
                    throw new Exception("User not found.");
                }
                _logger.LogInformation($"Fetching announcements for target type: {targetType}");
                var announcements = await _repo.GetByTargetTypeAsync(targetType);
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation($"No announcements found for target type: {targetType}");
                    return Enumerable.Empty<GetAnnouncementDto>();
                }
                return announcements.Select(a => new GetAnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    TargetType = a.TargetType,
                    TargetId = a.TargetId,
                    IsActive = a.IsActive,
                    ExpirationDate = a.ExpirationDate,
                    AttachmentUrl = a.AttachmentUrl,
                    AudienceType = a.AudienceType,
                    CreatedById = currentUser.Id,
                    CreatedByName = $"{currentUser.firstname} {currentUser.lastname}".Trim(),
                    Created_at = a.Created_at
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching announcements for target type {targetType}: {ex.Message}", ex);
                throw; // Rethrow the exception to be handled by the caller
            }
        }

        public async Task<IEnumerable<GetAnnouncementDto>> GetByCreatedByAsync(Guid createdById, ClaimsPrincipal user)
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

                var currentUser = await _userManager.FindByEmailAsync(userEmailClaim);
                if (currentUser == null)
                {
                    _logger.LogWarning("User not found while creating announcement.");
                    throw new Exception("User not found.");
                }
                var announcements = await _repo.GetByCreatedByAsync(createdById);
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation($"No announcements found created by user ID: {createdById}");
                    return Enumerable.Empty<GetAnnouncementDto>();
                }
                return announcements.Select(a => new GetAnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    TargetType = a.TargetType,
                    TargetId = a.TargetId,
                    IsActive = a.IsActive,
                    ExpirationDate = a.ExpirationDate,
                    AttachmentUrl = a.AttachmentUrl,
                    AudienceType = a.AudienceType,
                    CreatedById = a.CreatedById,
                    CreatedByName = a.CreatedBy.UserName,
                    Created_at = a.Created_at
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching announcements created by user ID {createdById}: {ex.Message}", ex);
                throw; // Rethrow the exception to be handled by the caller
            }
        }

        public async Task<IEnumerable<GetAnnouncementDto>> GetActiveAsync()
        {
            try
            {
                _logger.LogInformation("Fetching active announcements");
                var announcements = await _repo.GetActiveAsync();
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation("No active announcements found");
                    return Enumerable.Empty<GetAnnouncementDto>();
                }
                return announcements.Select(a => new GetAnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    TargetType = a.TargetType,
                    TargetId = a.TargetId,
                    IsActive = a.IsActive,
                    ExpirationDate = a.ExpirationDate,
                    AttachmentUrl = a.AttachmentUrl,
                    AudienceType = a.AudienceType,
                    CreatedById = a.CreatedById,
                    CreatedByName = a.CreatedBy?.UserName ?? "N/A",
                    Created_at = a.Created_at
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching active announcements: {ex.Message}", ex);
                throw; // Rethrow the exception to be handled by the caller
            }
        }

        public async Task<IEnumerable<GetAnnouncementDto>> GetExpiredAsync()
        {
            try
            {
                _logger.LogInformation("Fetching expired announcements");
                var announcements = await _repo.GetExpiredAsync();
                if (announcements == null || !announcements.Any())
                {
                    _logger.LogInformation("No expired announcements found");
                    return Enumerable.Empty<GetAnnouncementDto>();
                }
                return announcements.Select(a => new GetAnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    TargetType = a.TargetType,
                    TargetId = a.TargetId,
                    IsActive = a.IsActive,
                    ExpirationDate = a.ExpirationDate,
                    AttachmentUrl = a.AttachmentUrl,
                    AudienceType = a.AudienceType,
                    CreatedById = a.CreatedById,
                    CreatedByName = a.CreatedBy?.UserName ?? "N/A",
                    Created_at = a.Created_at
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching expired announcements: {ex.Message}", ex);
                throw; // Rethrow the exception to be handled by the caller
            }
        }
    }
}
