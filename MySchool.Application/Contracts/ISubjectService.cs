using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface ISubjectService
    {
        Task<IEnumerable<GetSubjectDto>> GetAllAsync();
        Task<GetSubjectDto?> GetByIdAsync(Guid id,ClaimsPrincipal user);
        Task<GetSubjectDto?> CreateAsync(CreateSubjectDto dto,ClaimsPrincipal user);
        Task<GetSubjectDto?> UpdateAsync(Guid Id, UpdateSubjectDto dto,ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
    }
}
