using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    public class AssignmentRepository : GenericRepository<Assigment>, IAssigmentRepository
    {
        private readonly ILogger<GenericRepository<Assigment>> _logger;
        private readonly IApplicationUserManager _userManager;

        public AssignmentRepository(AppDbContext context,ILogger<GenericRepository<Assigment>> logger,IApplicationUserManager userManager) : base(context, logger)
        {
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<IEnumerable<Assigment>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user)
        {
            var userEmailClaim = user.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmailClaim))
            {
                _logger.LogWarning("User email claim not found.");
                return Enumerable.Empty<Assigment>();
            }
            var currentUser = await _userManager.GetUserByEmailAsync(userEmailClaim);
            _logger.LogInformation("Fetching assignments for ClassRoomId {ClassRoomId} and UserId {UserId}", classRoomId, userEmailClaim);
            return await _context.Assignments
                .Where(a => a.ClassRoomId == classRoomId)
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assigment>> GetByCreatorIdAsync(Guid teacherId, ClaimsPrincipal user)

        {
            var Email = user.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(Email))
            {
                _logger.LogWarning("User email claim not found.");
                return Enumerable.Empty<Assigment>();
            }
            var currentUser = await _userManager.FindByEmailAsync(Email);
            _logger.LogInformation("Fetching assignments for TeacherId: {TeacherId}", teacherId);
            return await _context.Assignments
                .Where(a => a.CreatedById == teacherId)
                .Include(a => a.Subject)
                .Include(a => a.ClassRoom)
                .Include(a => a.Submissions)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assigment>> GetByDueDateAsync(DateTime dueDate)
        {
            return await _context.Assignments
                .Where(a => a.Deadline.Date == dueDate.Date)
                .Include(a => a.Subject)
                .Include(a => a.ClassRoom)
                .ToListAsync();
        }

        public async Task<Assigment?> GetWithDetailsAsync(Guid id)
        {

            return await _context.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .ThenInclude(s => s.Student)
                .Include(a => a.ClassRoom)
                .Include(a => a.CreatedBy)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Assigment?> GetWithSubmissionsAsync(Guid id)
        {
            return await _context.Assignments
                .Include(a => a.Submissions)
                .ThenInclude(s => s.Student)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
