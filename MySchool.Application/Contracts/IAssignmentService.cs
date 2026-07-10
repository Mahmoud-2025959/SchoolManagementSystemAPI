using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IAssignmentService
    {
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<AssignmentDto?> GetByIdAsync(Guid id, ClaimsPrincipal user);
        Task<IEnumerable<AssignmentDto>> GetAllAsync();
        Task<AssignmentDto> CreateAsync(CreateAssignmentDto dto,ClaimsPrincipal user);
        Task<IEnumerable<AssignmentDto>> GetByCreatorIdAsync(Guid teacherId, ClaimsPrincipal user);
        Task<AssignmentDto?> UpdateAsync(Guid id, UpdateAssignmentDto dto, ClaimsPrincipal user);
        Task<IEnumerable<AssignmentDto>> GetByClassRoomIdAsync(Guid classRoomId, ClaimsPrincipal user);
        Task<IEnumerable<AssignmentDto>> GetByDueDateAsync(DateTime dueDate, ClaimsPrincipal user);
        Task<AssignmentDto?> GetWithDetailsAsync(Guid id, ClaimsPrincipal user);




    }
}
