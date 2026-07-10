using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    public class GuardianRepository : GenericRepository<Guardian>, IGuardianRepository
    {
        private readonly ILogger<GenericRepository<Guardian>> _logger;

        public GuardianRepository(AppDbContext context, ILogger<GenericRepository<Guardian>> logger)
            : base(context, logger)
        {
            _logger = logger;
        }
        public async Task<IEnumerable<Guardian>> GetGuardiansByUserIdAsync(Guid guardianUserId)
        {
            return await _dbSet
                .Where(g => g.GuardianUserId == guardianUserId)
                .Include(g => g.Student)
                .ToListAsync();
        }
        public async Task<Guardian?> GetGuardianWithStudentAsync(Guid guardianId)
        {
            return await _context.Guardians
                .Include(g => g.Student)
                .FirstOrDefaultAsync(g => g.Id == guardianId);
        }

        public async Task<IEnumerable<Guardian>> GetByStudentIdAsync(Guid studentId)
        {
            _logger.LogInformation("Fetching guardians for student with ID: {StudentId}", studentId);
            return await _dbSet.Where(g => g.StudentId == studentId).ToListAsync();
        }

        public async Task<IEnumerable<Guardian>> GetByUserIdAsync(Guid userId)
        {
            _logger.LogInformation("Fetching guardians for user with ID: {UserId}", userId);
            return await _dbSet.Where(g => g.GuardianUserId == userId).ToListAsync();
        }
    }
}
