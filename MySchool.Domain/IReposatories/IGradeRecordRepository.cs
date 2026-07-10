using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IGradeRecordRepository : IGenericRepository<GradeRecord>
    {
        Task<IEnumerable<GradeRecord>> GetByStudentIdAsync(Guid studentId);
        Task<IEnumerable<GradeRecord>> GetBySubjectIdAsync(Guid subjectId);
        Task<IEnumerable<GradeRecord>> GetByGradeIdAsync(Guid gradeId);
    }
}
