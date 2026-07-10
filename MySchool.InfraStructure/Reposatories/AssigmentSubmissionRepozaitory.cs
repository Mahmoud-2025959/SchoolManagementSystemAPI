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
    public class AssigmentSubmissionRepozaitory : GenericRepository<AssigmentSubmission>, IAssigmentSubmissionRepozaitory
    {
        private readonly AppDbContext _context;
        private readonly ILogger<GenericRepository<AssigmentSubmission>> _logger;

        public AssigmentSubmissionRepozaitory(AppDbContext context, 
            ILogger<GenericRepository<AssigmentSubmission>> logger) : base(context, logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<AssigmentSubmission?> GetByIdWithRelationsAsync(Guid id)
        {
            return await _context.AssignmentSubmissions
                .Include(s => s.Student)
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<IEnumerable<AssigmentSubmission>> GetAllSubmissionsAsync()
        {
            try
            {
                var submissions = await _context.AssignmentSubmissions
                    .Include(s => s.Assignment)
                    .Include(s => s.Student)
                    .Include(s => s.CreatedBy)
                    .ToListAsync();

                return submissions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all assignment submissions");
                throw;
            }
        }

        public async Task<double> GetAverageGradeByAssignmentIdAsync(Guid assignmentId)
        {
            var average = await _context.AssignmentSubmissions
                .Where(s => s.AssignmentId == assignmentId && s.Grade.HasValue)
                .AverageAsync(s => (double?)s.Grade) ?? 0.0;

            _logger.LogInformation("Average grade for assignment ID {AssignmentId} = {Average}", assignmentId, average);
            return average;
        }

        public async Task<double> GetAverageGradeByStudentIdAsync(Guid studentId)
        {
            var average = await _context.AssignmentSubmissions
                .Where(s => s.StudentId == studentId && s.Grade.HasValue)
                .AverageAsync(s => (double?)s.Grade) ?? 0.0;

            _logger.LogInformation("Average grade for student ID {StudentId} = {Average}", studentId, average);
            return average;
        }

        public async Task<double> GetOverallAverageGradeAsync()
        {
            var average = await _context.AssignmentSubmissions
                .Where(s => s.Grade.HasValue)
                .AverageAsync(s => (double?)s.Grade) ?? 0.0;

            _logger.LogInformation("Overall average grade across all submissions = {Average}", average);
            return average;
        }

        public async Task<int> GetSubmissionCountByAssignmentIdAsync(Guid assignmentId)
        {
            var count = await _context.AssignmentSubmissions
                .CountAsync(s => s.AssignmentId == assignmentId);

            _logger.LogInformation("Submission count for assignment ID {AssignmentId} = {Count}", assignmentId, count);
            return count;
        }

        public async Task<int> GetSubmissionCountByStudentIdAsync(Guid studentId)
        {
            var count = await _context.AssignmentSubmissions
                .CountAsync(s => s.StudentId == studentId);

            _logger.LogInformation($"Submission count for student ID {studentId} = {count}");
            return count;
        }

        public async Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByAssignmentIdAsync(Guid assignmentId)
        {
            var submissions = await _context.AssignmentSubmissions
                .Where(s => s.AssignmentId == assignmentId)
                .Include(s => s.Student)
                .Include(s => s.Assignment)
                .ToListAsync();

            _logger.LogInformation($"Fetched {submissions.Count} submissions for assignment ID {assignmentId}" );
            return submissions;
        }

        public async Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByStudentIdAsync(Guid studentId)
        {
            var submissions = await _context.AssignmentSubmissions
                .Where(s => s.StudentId == studentId)
                .Include(s => s.Assignment)
                .ToListAsync();

            _logger.LogInformation($"Fetched {submissions.Count} submissions for student ID {studentId}" );
            return submissions;
        }

        public async Task<int> GetTotalSubmissionCountAsync()
        {
            var count = await _context.AssignmentSubmissions.CountAsync();
            _logger.LogInformation($"Total number of submissions = {count}" );
            return count;
        }
    }
}
