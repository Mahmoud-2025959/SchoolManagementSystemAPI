using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface ITimeTableRepository : IGenericRepository<TimeTable>
    {
        Task<IEnumerable<TimeTable>> GetByClassRoomIdAsync(Guid classRoomId);
        Task<IEnumerable<TimeTable>> GetBySubjectIdAsync(Guid subjectId);
        Task<IEnumerable<TimeTable>> GetByTeacherIdAsync(Guid teacherId);
        Task<IEnumerable<TimeTable>> GetByDayAsync(DayOfWeek day);
    }
}
