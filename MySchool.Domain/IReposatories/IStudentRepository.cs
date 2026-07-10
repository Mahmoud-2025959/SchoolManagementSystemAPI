using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<IEnumerable<Student>> GetStudentsByNameAsync(string name);
        Task<IEnumerable<Student>> GetStudentsByClassRoomIdAsync(Guid classRoomId);
        Task<bool> HasUnpaidFeesAsync(Guid studentId);
        Task<Student?> GetStudentWithDetailsAsync(Guid id);


    }
}
