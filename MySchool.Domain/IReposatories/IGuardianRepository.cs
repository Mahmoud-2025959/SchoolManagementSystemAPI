using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IGuardianRepository : IGenericRepository<Guardian>
    {
        Task<IEnumerable<Guardian>> GetByStudentIdAsync(Guid studentId);
        Task<IEnumerable<Guardian>> GetByUserIdAsync(Guid userId);
        Task<IEnumerable<Guardian>> GetGuardiansByUserIdAsync(Guid guardianUserId);
        Task<Guardian?> GetGuardianWithStudentAsync(Guid guardianId);

    }
}
