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
    public class ClassRoomRepository
        :GenericRepository<ClassRoom> ,IClassRoomRepository
    {

        private readonly AppDbContext _context;
        private readonly ILogger<ClassRoomRepository> _logger;

        public ClassRoomRepository(AppDbContext context, ILogger<ClassRoomRepository> logger) : base(context, logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ Get all classrooms with all related data
        public async Task<IEnumerable<ClassRoom>> GetAllWithDetailsAsync()
        {
            return await _context.ClassRooms
                .Include(c => c.Students)
                .Include(c => c.Enrollments)
                .Include(c => c.Timetables)
                .Include(c => c.Attendances)
                .Include(c => c.GradeRecordes)
                .Include(c => c.Assignments)
                .Include(c => c.ClassTeacher) 
                .ToListAsync();
        }

        public async Task<ClassRoom> GetByIdWithDetailsAsync(Guid id)
        {
            try
            {
                var classroom = await _context.ClassRooms
                   .Include(c => c.Students)
                   .Include(c => c.Assignments)
                   .Include(c => c.ClassTeacher)
                   .FirstOrDefaultAsync(c => c.Id == id);
                return classroom;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching classroom with ID: {id}", id);
                throw new KeyNotFoundException($"ClassRoom with ID {id} not found.");
            }
        }

        // ✅ Get classrooms created by a specific teacher
        public async Task<IEnumerable<ClassRoom>> GetByCreatorIdAsync(Guid classTeacherId)
        {
            _logger.LogInformation("Fetching classrooms for ClassTeacherId: {classTeacherId}", classTeacherId);
            return await _context.ClassRooms
                .Where(c => c.ClassTeacherId == classTeacherId)
                .Include(c => c.Students)
                .Include(c => c.Assignments)
                .ToListAsync();
        }
        
        // ✅ Get classrooms by grade level
        public async Task<IEnumerable<ClassRoom>> GetByGradeLevelAsync(string gradeLevel)
        {
            _logger.LogInformation("Fetching classrooms for GradeLevel: {gradeLevel}", gradeLevel);
            return await _context.ClassRooms
                .Where(c => c.GradeLevel == gradeLevel)
                .Include(c => c.Students)
                .ToListAsync();
        }

        // ✅ Check if classroom name already exists
        public async Task<bool> IsNameExistsAsync(string name)
        {
            _logger.LogInformation("Checking if classroom name exists: {name}", name);
            return await _context.ClassRooms.AnyAsync(c => c.Name.ToLower() == name.ToLower());
        }

        // ✅ Count all classrooms
        public async Task<int> CountAsync()
        {
            _logger.LogInformation("Counting all classrooms in the database.");
            return await _context.ClassRooms.CountAsync();
        }

        // ✅ Delete classrooms by grade level
        public async Task DeleteByGradeAsync(string gradeLevel)
        {
            _logger.LogInformation("Deleting classrooms for GradeLevel: {gradeLevel}", gradeLevel);
            var classrooms = await _context.ClassRooms
                .Where(c => c.GradeLevel == gradeLevel)
                .ToListAsync();

            _context.ClassRooms.RemoveRange(classrooms);
            await _context.SaveChangesAsync();
        }
    }
}
