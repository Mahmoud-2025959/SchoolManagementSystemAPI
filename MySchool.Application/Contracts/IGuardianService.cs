using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IGuardianService
    {
        Task<GetGuardianDto?> CreateAsync(CreateGuardianDto dto,ClaimsPrincipal user);
        Task<GetGuardianDto?> GetByIdAsync(Guid id,ClaimsPrincipal user);
        Task<IEnumerable<GetGuardianDto>> GetByStudentIdAsync(Guid studentId,ClaimsPrincipal user);
        Task<bool> UpdateAsync(Guid id, UpdateGuardianDto dto,ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<GetGuardianDto?> GetByGuardianUserIdAsync(Guid guardianUserId);
    }
}
