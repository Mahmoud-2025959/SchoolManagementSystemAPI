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
    public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
    {
        private readonly ILogger<GenericRepository<Attendance>> _logger;

        public AttendanceRepository(AppDbContext context, ILogger<GenericRepository<Attendance>> logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<Attendance>> GetByStudentIdAsync(Guid studentId)
        {
            _logger.LogInformation("Fetching attendances for student ID {StudentId}", studentId);
            return await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.ClassRoom)
                .Include(a => a.CreatedBy)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Created_at)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByClassRoomIdAsync(Guid classRoomId)
        {
            _logger.LogInformation("Fetching attendances for class room ID {ClassRoomId}", classRoomId);
            return await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.ClassRoom)
                .Include(a => a.CreatedBy)
                .Where(a => a.ClassRoomId == classRoomId)
                .OrderByDescending(a => a.Created_at)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByDateRangeAsync(DateTime from, DateTime to, Guid? classRoomId = null)
        {
            _logger.LogInformation("Fetching attendances from {From} to {To} for class room ID {ClassRoomId}", from, to, classRoomId);
            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.ClassRoom)
                .Include(a => a.CreatedBy)
                .AsQueryable();

            query = query.Where(a => a.Created_at.Date >= from.Date && a.Created_at.Date <= to.Date);

            if (classRoomId.HasValue)
                query = query.Where(a => a.ClassRoomId == classRoomId.Value);

            return await query.OrderByDescending(a => a.Created_at).ToListAsync();
        }

        public async Task<int> GetAttendanceCountByStudentIdAsync(Guid studentId, DateTime? from = null, DateTime? to = null)
        {
            var query = _context.Attendances.Where(a => a.StudentId == studentId);

            if (from.HasValue) query = query.Where(a => a.Created_at.Date >= from.Value.Date);
            if (to.HasValue) query = query.Where(a => a.Created_at.Date <= to.Value.Date);

            return await query.CountAsync();
        }

        public async Task<int> GetAttendanceCountByClassRoomIdAsync(Guid classRoomId, DateTime? from = null, DateTime? to = null)
        {
            var query = _context.Attendances.Where(a => a.ClassRoomId == classRoomId);

            if (from.HasValue) query = query.Where(a => a.Created_at.Date >= from.Value.Date);
            if (to.HasValue) query = query.Where(a => a.Created_at.Date <= to.Value.Date);

            return await query.CountAsync();
        }
    }
}

