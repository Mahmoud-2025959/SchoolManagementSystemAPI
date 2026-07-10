using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IAssigmentSubmissionRepozaitory : IGenericRepository<AssigmentSubmission>
    {

        Task<int> GetSubmissionCountByStudentIdAsync(Guid studentId);
        Task<int> GetSubmissionCountByAssignmentIdAsync(Guid assignmentId);
        Task<int> GetTotalSubmissionCountAsync();
        Task<double> GetAverageGradeByStudentIdAsync(Guid studentId);
        Task<double> GetAverageGradeByAssignmentIdAsync(Guid assignmentId);
        Task<double> GetOverallAverageGradeAsync();
        Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByStudentIdAsync(Guid studentId);
        Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByAssignmentIdAsync(Guid assignmentId);
        Task<IEnumerable<AssigmentSubmission>> GetAllSubmissionsAsync();

        Task<AssigmentSubmission?> GetByIdWithRelationsAsync(Guid id);

    }
}
