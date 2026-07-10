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
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly ILogger<SubjectService> _logger;
        private readonly IApplicationUserManager _userManager;

        public SubjectService(ISubjectRepository subjectRepository, ILogger<SubjectService> logger,IApplicationUserManager userManager)
        {
            _subjectRepository = subjectRepository;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<IEnumerable<GetSubjectDto>> GetAllAsync()
        {
            var subjects = await _subjectRepository.GetAllAsync();
            return subjects.Select(s => new GetSubjectDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Created_at = s.Created_at,
                Updated_at = s.Updated_at,
                
            });
        }

        public async Task<GetSubjectDto?> GetByIdAsync(Guid id, ClaimsPrincipal user)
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
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null) return null;

            return new GetSubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Description = subject.Description,
                Created_at = subject.Created_at,
                Updated_at = subject.Updated_at,
                UserName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
            };
        }

        public async Task<GetSubjectDto?> CreateAsync(CreateSubjectDto dto, ClaimsPrincipal user)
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
            if (await _subjectRepository.ExistsByNameAsync(dto.Name))
            {
                _logger.LogWarning("Subject with name {Name} already exists.", dto.Name);
                return null;
            }

            var subject = new Subject
            {
                Name = dto.Name,
                Description = dto.Description,
                Created_at = DateTime.UtcNow,
                Updated_at = DateTime.UtcNow
            };

            await _subjectRepository.AddAsync(subject);
            _logger.LogInformation("Created new subject: {Name}", dto.Name);

            return new GetSubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Description = subject.Description,
                Created_at = subject.Created_at,
                Updated_at = subject.Updated_at,
                UserName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
            };
        }

        public async Task<GetSubjectDto?> UpdateAsync(Guid Id, UpdateSubjectDto dto, ClaimsPrincipal user)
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
            var subject = await _subjectRepository.GetByIdAsync(Id);
            if (subject == null) return null;

            subject.Name = dto.Name;
            subject.Description = dto.Description;
            subject.Updated_at = DateTime.UtcNow;

            await _subjectRepository.UpdateAsync(subject);
            _logger.LogInformation("Updated subject with ID {Id}", Id);

            return new GetSubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Description = subject.Description,
                Created_at = subject.Created_at,
                Updated_at = subject.Updated_at,
                UserName = $"{currentUser.firstname} {currentUser.lastname}".Trim()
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
            var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
            if (currentUser == null)
            {
                _logger.LogWarning("User not found while fetching average grade.");
                throw new Exception("User not found.");
            }
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null) return false;

            await _subjectRepository.RemoveAsync(subject);
            _logger.LogInformation("Deleted subject with ID {Id}", id);
            return true;
        }
    }

}
