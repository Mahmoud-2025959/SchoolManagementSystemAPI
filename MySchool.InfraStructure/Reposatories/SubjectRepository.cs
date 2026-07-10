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
    public class SubjectRepository :GenericRepository<Subject>, ISubjectRepository
    {

        private readonly ILogger<SubjectRepository> _logger;

        public SubjectRepository(AppDbContext context, ILogger<SubjectRepository> logger)
            : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            try
            {
                _logger.LogInformation("Checking if subject with name '{Name}' exists.", name);
                return await _context.Subjects
                    .AnyAsync(s => s.Name.ToLower() == name.ToLower());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking if subject '{Name}' exists.", name);
                throw;
            }
        }

        public async Task<IEnumerable<Subject>> GetAllWithDetailsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all subjects with details.");
                return await _context.Subjects
                    .Include(s => s.Assignments)
                    .Include(s => s.GradeRecords)
                    .Include(s => s.ClassRooms)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all subjects with details.");
                throw;
            }
        }

        public async Task<Subject?> GetByIdWithDetailsAsync(Guid id)
        {
            try
            {
                _logger.LogInformation("Fetching subject with ID {Id} and details.", id);
                return await _context.Subjects
                    .Include(s => s.Assignments)
                    .Include(s => s.GradeRecords)
                    .Include(s => s.ClassRooms)
                    .FirstOrDefaultAsync(s => s.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching subject with ID {Id}", id);
                throw;
            }
        }
    }
}

