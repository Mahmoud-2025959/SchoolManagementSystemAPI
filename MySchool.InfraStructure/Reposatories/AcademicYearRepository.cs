using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;

namespace MySchool.InfraStructure.Reposatories
{
    public class AcademicYearRepository : GenericRepository<AcademicYear>, IAcademicYearRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<GenericRepository<AcademicYear>> _logger;

        public AcademicYearRepository(AppDbContext context, ILogger<GenericRepository<AcademicYear>> logger)
            : base(context, logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<AcademicYear?> GetCurrentYearAsync()
        {
            return await _context.AcademicYears
                .Include(y => y.Semesters)
                .FirstOrDefaultAsync(y => y.IsCurrent);
        }

        public async Task<AcademicYear?> GetYearWithSemestersAsync(Guid id)
        {
            return await _context.AcademicYears
                .Include(y => y.Semesters)
                .FirstOrDefaultAsync(y => y.Id == id);
        }
    }

    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<GenericRepository<Semester>> _logger;

        public SemesterRepository(AppDbContext context, ILogger<GenericRepository<Semester>> logger)
            : base(context, logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Semester>> GetByAcademicYearIdAsync(Guid academicYearId)
        {
            return await _context.Semesters
                .Where(s => s.AcademicYearId == academicYearId)
                .ToListAsync();
        }

        public async Task<Semester?> GetCurrentSemesterAsync()
        {
            return await _context.Semesters
                .FirstOrDefaultAsync(s => s.IsCurrent);
        }
    }
}
