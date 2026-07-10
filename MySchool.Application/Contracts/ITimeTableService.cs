using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface ITimeTableService
    {
        Task<IEnumerable<GetTimeTableDto>> GetAllAsync();
        Task<GetTimeTableDto?> GetByIdAsync(Guid id,ClaimsPrincipal user);
        Task<GetTimeTableDto> CreateAsync(CreateTimeTableDto dto,ClaimsPrincipal user);
        Task<GetTimeTableDto?> UpdateAsync(Guid id, UpdateTimeTableDto dto,ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<IEnumerable<GetTimeTableDto>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user);
        Task<IEnumerable<GetTimeTableDto>> GetBySubjectIdAsync(Guid subjectId, ClaimsPrincipal user);
        Task<IEnumerable<GetTimeTableDto>> GetByTeacherIdAsync(Guid teacherId, ClaimsPrincipal user);
        Task<IEnumerable<GetTimeTableDto>> GetByDayAsync(DayOfWeek day ,ClaimsPrincipal user);
    }
}
