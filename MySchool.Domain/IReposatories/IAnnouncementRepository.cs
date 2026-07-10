using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IAnnouncementRepository :IGenericRepository<Announcement>
    {
        Task<IEnumerable<Announcement>> GetByTargetTypeAsync(string targetType);
        Task<IEnumerable<Announcement>> GetByCreatedByAsync(Guid createdById);
        Task<IEnumerable<Announcement>> GetActiveAsync();
        Task<IEnumerable<Announcement>> GetExpiredAsync();
    }
}
