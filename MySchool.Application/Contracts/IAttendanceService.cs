using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IAttendanceService
    {
        Task<GetAttendanceDto> AddAsync(CreateAttendanceDto dto,ClaimsPrincipal user);
        Task<GetAttendanceDto?> UpdateAsync(Guid Id, UpdateAttendanceDto dto,ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id,ClaimsPrincipal user);
        Task<IEnumerable<GetAttendanceDto>> GetAllAsync();
        Task<GetAttendanceDto?> GetByIdAsync(Guid id, ClaimsPrincipal user);
        Task<IEnumerable<GetAttendanceDto>> GetByStudentIdAsync(Guid studentId, ClaimsPrincipal user);
        Task<IEnumerable<GetAttendanceDto>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user);
        Task<IEnumerable<GetAttendanceDto>> GetByDateRangeAsync(DateTime from, DateTime to, ClaimsPrincipal user, Guid? classRoomId = null);
        Task<int> GetAttendanceCountByStudentIdAsync(Guid studentId, ClaimsPrincipal user, DateTime? from = null, DateTime? to = null);
        Task<int> GetAttendanceCountByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user, DateTime? from = null, DateTime? to = null);
    }
}
