using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IClassRoomService
    {
        Task<IEnumerable<ClassRoomDto>> GetAllAsync();
        Task<ClassRoomDto?> GetByIdAsync(Guid id,ClaimsPrincipal user);
        Task<ClassRoomDto> CreateAsync(CreateClassRoomDto dto,ClaimsPrincipal user);
        Task<ClassRoomDto?> UpdateAsync(Guid id, UpdateClassRoomDto dto,ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<IEnumerable<ClassRoomDto>> GetByCreatorIdAsync(Guid classTeacherId, ClaimsPrincipal user);
    }
}
