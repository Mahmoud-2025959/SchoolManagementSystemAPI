using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface ISubjectRepository : IGenericRepository<Subject>
    {
        Task<IEnumerable<Subject>> GetAllWithDetailsAsync();
        Task<Subject?> GetByIdWithDetailsAsync(Guid id);
        Task<bool> ExistsByNameAsync(string name);
    }
}
