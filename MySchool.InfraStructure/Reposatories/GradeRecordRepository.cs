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
    public class GradeRecordRepository : GenericRepository<GradeRecord>, IGradeRecordRepository
    {
        private readonly ILogger<GenericRepository<GradeRecord>> _logger;

        public GradeRecordRepository(AppDbContext context, ILogger<GenericRepository<GradeRecord>> logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<GradeRecord>> GetByStudentIdAsync(Guid studentId)
        {
            _logger.LogInformation("Fetching GradeRecords for Student ID {StudentId}", studentId);
            return await _context.GradeRecords
                .Where(g => g.StudentId == studentId)
                .Include(g => g.Subject)
                .Include(g => g.Grade)
                .ToListAsync();
            
        }

        public async Task<IEnumerable<GradeRecord>> GetBySubjectIdAsync(Guid subjectId)
        {
            _logger.LogInformation("Fetching GradeRecords for Subject ID {SubjectId}", subjectId);
            return await _context.GradeRecords
                .Where(g => g.SubjectId == subjectId)
                .Include(g => g.Student)
                .ToListAsync();
        }

        public async Task<IEnumerable<GradeRecord>> GetByGradeIdAsync(Guid gradeId)
        {
            _logger.LogInformation("Fetching GradeRecords for Grade ID {GradeId}", gradeId);
            return await _context.GradeRecords
                .Where(g => g.GradeId == gradeId)
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .ToListAsync();
        }
    }
}
