using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        private readonly AppDbContext _Context;
        private readonly ILogger<GenericRepository<Student>> _logger;

        public StudentRepository(AppDbContext context,ILogger<GenericRepository<Student>> logger) : base(context,logger)
        {
            _Context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetStudentsByClassRoomIdAsync(Guid classRoomId)
        {
            try
            {
                _logger.LogInformation("Fetching students for ClassRoomId: {classRoomId}", classRoomId);
                return await _context.Students
                                     .Where(s => s.ClassRoomId == classRoomId)
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching students for ClassRoomId: {classRoomId}", classRoomId);
                throw;
            }
        }

        public async Task<IEnumerable<Student>> GetStudentsByNameAsync(string name)
        {
            try
            {
                _logger.LogInformation("Fetching students with name containing: {name}", name);
                return await _Context.Students
                                     .Where(s => EF.Functions.Like(s.FullName, $"%{name}%"))
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching students with name containing: {name}", name);
                throw new  ArgumentException();
            }
        }

        public Task<Student?> GetStudentWithDetailsAsync(Guid id)
        {
            try
            {
                _logger.LogInformation("Fetching student with details for Id: {id}", id);
                return _Context.Students
                               .Include(s => s.AssignmentSubmissions)
                               .Include(s => s.Attendances)
                               .Include(s => s.Fees)
                               .FirstOrDefaultAsync(s => s.Id == id);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error fetching student with details for Id: {id}", id);
                throw;
            }
        }

        public Task<bool> HasUnpaidFeesAsync(Guid studentId)
        {
            try
            {
                _logger.LogInformation("Checking unpaid fees for StudentId: {studentId}", studentId);
                return _Context.Fees
                               .AnyAsync(f => f.studentId == studentId && !f.IsPaid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking unpaid fees for StudentId: {studentId}", studentId);
                throw;
            }
        }
    }
}
