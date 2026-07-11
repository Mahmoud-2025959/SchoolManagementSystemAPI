using MySchool.Application.DTO;
using System.Security.Claims;

namespace MySchool.Application.Contracts
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllAsync();
        Task<TeacherDto?> GetByIdAsync(Guid id, ClaimsPrincipal user);
        Task<IEnumerable<TeacherDto>> GetByNameAsync(string name, ClaimsPrincipal user);
        Task<TeacherDto?> GetByUserIdAsync(Guid userId);
        Task<TeacherDto> CreateAsync(CreateTeacherDto dto, ClaimsPrincipal user);
        Task<TeacherDto?> UpdateAsync(Guid id, UpdateTeacherDto dto, ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
    }
}
