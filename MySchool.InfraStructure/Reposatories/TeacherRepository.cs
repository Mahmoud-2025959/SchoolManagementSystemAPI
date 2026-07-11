using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;

namespace MySchool.InfraStructure.Reposatories
{
    public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<GenericRepository<Teacher>> _logger;

        public TeacherRepository(AppDbContext context, ILogger<GenericRepository<Teacher>> logger)
            : base(context, logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Teacher>> GetTeachersByNameAsync(string name)
        {
            try
            {
                _logger.LogInformation("Fetching teachers with name containing: {name}", name);
                return await _context.Teachers
                    .Where(t => EF.Functions.Like(t.FullName, $"%{name}%"))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching teachers with name: {name}", name);
                throw;
            }
        }

        public async Task<Teacher?> GetTeacherWithDetailsAsync(Guid id)
        {
            try
            {
                _logger.LogInformation("Fetching teacher with details for Id: {id}", id);
                return await _context.Teachers
                    .Include(t => t.Subjects)
                    .Include(t => t.Assignments)
                    .Include(t => t.Timetables)
                    .Include(t => t.GradeRecords)
                    .FirstOrDefaultAsync(t => t.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching teacher with details for Id: {id}", id);
                throw;
            }
        }

        public async Task<Teacher?> GetTeacherByUserIdAsync(Guid userId)
        {
            try
            {
                _logger.LogInformation("Fetching teacher for UserId: {userId}", userId);
                return await _context.Teachers
                    .FirstOrDefaultAsync(t => t.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching teacher for UserId: {userId}", userId);
                throw;
            }
        }
    }
}
