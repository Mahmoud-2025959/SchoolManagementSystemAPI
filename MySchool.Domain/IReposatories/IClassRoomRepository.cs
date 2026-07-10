using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IClassRoomRepository : IGenericRepository<ClassRoom>
    {
        Task<IEnumerable<ClassRoom>> GetAllWithDetailsAsync();
        Task<ClassRoom> GetByIdWithDetailsAsync(Guid id);
        Task<IEnumerable<ClassRoom>> GetByCreatorIdAsync(Guid createdById);
        Task<IEnumerable<ClassRoom>> GetByGradeLevelAsync(string gradeLevel);
        Task<bool> IsNameExistsAsync(string name);
        Task<int> CountAsync();
        Task DeleteByGradeAsync(string gradeLevel);

    }
}
