using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<IEnumerable<Attendance>> GetByStudentIdAsync(Guid studentId);
        Task<IEnumerable<Attendance>> GetByClassRoomIdAsync(Guid classRoomId);
        Task<IEnumerable<Attendance>> GetByDateRangeAsync(DateTime from, DateTime to, Guid? classRoomId = null);
        Task<int> GetAttendanceCountByStudentIdAsync(Guid studentId, DateTime? from = null, DateTime? to = null);
        Task<int> GetAttendanceCountByClassRoomIdAsync(Guid classRoomId, DateTime? from = null, DateTime? to = null);
    }
}
