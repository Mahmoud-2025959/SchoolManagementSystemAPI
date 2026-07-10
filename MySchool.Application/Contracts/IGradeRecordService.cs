using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IGradeRecordService
    {
        Task<IEnumerable<GetGradeRecordDto>> GetAllAsync();
        Task<GetGradeRecordDto?> GetByIdAsync(Guid id, ClaimsPrincipal user);
        Task<GetGradeRecordDto> CreateAsync(CreateGradeRecordDto dto,ClaimsPrincipal user);
        Task<GetGradeRecordDto?> UpdateAsync(Guid id, UpdateGradeRecordDto dto, ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<IEnumerable<GetGradeRecordDto>> GetByStudentIdAsync(Guid studentId, ClaimsPrincipal user);
        Task<IEnumerable<GetGradeRecordDto>> GetBySubjectIdAsync(Guid subjectId, ClaimsPrincipal user);
        Task<IEnumerable<GetGradeRecordDto>> GetByGradeIdAsync(Guid gradeId, ClaimsPrincipal user);
    }
}
