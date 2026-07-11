using MySchool.Domain.Entities;

namespace MySchool.Domain.IReposatories
{
    public interface ITeacherRepository : IGenericRepository<Teacher>
    {
        Task<IEnumerable<Teacher>> GetTeachersByNameAsync(string name);
        Task<Teacher?> GetTeacherWithDetailsAsync(Guid id);
        Task<Teacher?> GetTeacherByUserIdAsync(Guid userId);
    }
}
