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
    public class TimeTableRepository : GenericRepository<TimeTable>, ITimeTableRepository
    {
        private readonly ILogger<GenericRepository<TimeTable>> _logger;

        public TimeTableRepository(AppDbContext context, ILogger<GenericRepository<TimeTable>> logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<TimeTable>> GetByClassRoomIdAsync(Guid classRoomId)
        {
            _logger.LogInformation("Fetching TimeTables for ClassRoom ID {ClassRoomId}", classRoomId);
            var Result = await _context.Timetables
                .Where(t => t.ClassRoomId == classRoomId)
                .Include(t => t.Subject)
                .ToListAsync();
            return Result;
        }

        public async Task<IEnumerable<TimeTable>> GetByDayAsync(DayOfWeek day)
        {
            _logger.LogInformation("Fetching TimeTables for Day {Day}", day);
            var Result = await _context.Timetables
                .Where(t => t.Day == day)
                .Include(t => t.Subject).
                ToListAsync();
            return Result;
        }

        public async Task<IEnumerable<TimeTable>> GetBySubjectIdAsync(Guid subjectId)
        {
            _logger.LogInformation("Fetching TimeTables for Subject ID {SubjectId}", subjectId);
            var Result = await _context.Timetables
                .Where(t => t.SubjectId == subjectId)
                .Include(t => t.Subject)
                .ToListAsync();
            return Result;
        }

        public async Task<IEnumerable<TimeTable>> GetByTeacherIdAsync(Guid teacherId)
        {
            _logger.LogInformation("Fetching TimeTables for Teacher ID {TeacherId}", teacherId);
            var Result = await _context.Timetables
                .Where(t => t.CreatedById == teacherId)
                .Include(t => t.Subject)
                .ToListAsync();
            return Result;

        }
    }
}
