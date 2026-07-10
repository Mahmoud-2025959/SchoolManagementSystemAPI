using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IAssigmentRepository :IGenericRepository<Assigment>
    {
        Task<IEnumerable<Assigment>> GetByClassRoomIdAsync(Guid classRoomId,ClaimsPrincipal user);
        Task<Assigment?> GetWithSubmissionsAsync(Guid id);
        Task<Assigment?> GetWithDetailsAsync(Guid id);
        //Task GetByCreatorIdAsync(int teacherId, ClaimsPrincipal data);
        Task<IEnumerable<Assigment>> GetByCreatorIdAsync(Guid teacherId, ClaimsPrincipal user);

        Task<IEnumerable<Assigment>> GetByDueDateAsync(DateTime dueDate);
    }
}
