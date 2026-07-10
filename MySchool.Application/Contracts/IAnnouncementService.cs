using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IAnnouncementService
    {
        Task<GetAnnouncementDto> CreateAsync(CreateAnnouncementDto dto, ClaimsPrincipal user);
        Task<IEnumerable<GetAnnouncementDto>> GetAllAsync();
        Task<GetAnnouncementDto?> GetByIdAsync(Guid id, ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<GetAnnouncementDto?> UpdateAsync(Guid id,UpdateAnnouncementDto dto, ClaimsPrincipal user);
        Task <IEnumerable<GetAnnouncementDto>> GetByTargetTypeAsync(string targetType, ClaimsPrincipal user);
        Task<IEnumerable<GetAnnouncementDto>> GetByCreatedByAsync(Guid createdById, ClaimsPrincipal user);
        Task<IEnumerable<GetAnnouncementDto>> GetActiveAsync();
        Task<IEnumerable<GetAnnouncementDto>> GetExpiredAsync();


    }
}
