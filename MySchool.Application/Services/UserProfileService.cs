using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Application.Contracts;
using MySchool.Application.DTO.AuthDTO;
using MySchool.Application.Models;
using MySchool.Domain.Entities;
using MySchool.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IApplicationDbContext _context;
        private readonly IValidator<UpdateUserProfileModel> _updateValidator;
        private readonly ILogger<UserProfileService> _logger;

        public UserProfileService(IApplicationDbContext context, IValidator<UpdateUserProfileModel> updateValidator,ILogger<UserProfileService> logger)
        {
            _context = context;
            _updateValidator = updateValidator;
            _logger = logger;
        }

        public async Task<Result> UpdateUserProfileAsync(Guid UserId,UpdateUserProfileModel model)
        {
            try
            {
                var validation = await _updateValidator.ValidateAsync(model);
                if (!validation.IsValid)
                {
                    return Result.Failure(validation.Errors.Select(e => e.ErrorMessage));
                }

                var user = await _context.Users.FindAsync(UserId);
                if (user == null)
                    return Result.Failure("User not found.");

                var oldUserName = user.UserName;
                var oldEmail = user.Email;

                user.UserName = model.UserName ?? user.UserName;
                user.Email = model.Email ?? user.Email;
                user.profilepictureurl = model.ProfilePictureUrl ?? user.profilepictureurl;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Profile updated successfully for user: {UserId}. Changes - Username: {OldUsername} -> {NewUsername}, Email: {OldEmail} -> {NewEmail}",
                      UserId, oldUserName, user.UserName, oldEmail, user.Email);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating profile for user: {UserId}");
                return Result.Failure($"An error occurred while updating profile: {ex.Message}");
            }
        }

        public async Task<Result> RequestDeleteAsync(Guid userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found for deletion request: {UserId}", userId);
                    return Result.Failure("User not found.");
                }
                user.RequestedDeleteAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing deletion request for user: {UserId}", userId);
                return Result.Failure($"An error occurred while requesting deletion: {ex.Message}");
            }
        }

        public async Task<Result<int>> DeleteExpiredRequestsAsync()
        {
            try
            {
                var threshold = DateTime.UtcNow.AddDays(-30);
                var toDelete = await _context.Users
                    .Where(u => u.RequestedDeleteAt != null && u.RequestedDeleteAt < threshold)
                    .ToListAsync();

                if (!toDelete.Any())
                {
                    _logger.LogInformation("No expired deletion requests found");
                    return Result<int>.Success(0);
                }

                var userIds = toDelete.Select(u => u.Id).ToList();
                _context.Users.RemoveRange(toDelete);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted {Count} expired user accounts: {UserIds}", toDelete.Count, string.Join(", ", userIds));
                return Result<int>.Success(toDelete.Count);
            }
        
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting expired requests");
                return Result<int>.Failure($"An error occurred while deleting expired requests: {ex.Message}");
            }

        }
        public async Task<Result<UserProfileResponse>> GetUserProfileAsync(Guid userId)
        {
            try
            {
                var user = await _context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => new UserProfileResponse
                    {
                        UserId = u.Id,
                        UserName = u.UserName,
                        Email = u.Email,
                        ProfilePictureUrl = u.profilepictureurl,
                        RequestedDeleteAt = u.RequestedDeleteAt
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    _logger.LogWarning("User profile not found: {UserId}", userId);
                    return Result<UserProfileResponse>.Failure("User not found.");
                }

                return Result<UserProfileResponse>.Success(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile for user: {UserId}", userId);
                return Result<UserProfileResponse>.Failure($"An error occurred while getting profile: {ex.Message}");
            }
        }
    }
}


