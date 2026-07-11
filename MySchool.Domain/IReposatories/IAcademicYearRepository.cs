using MySchool.Domain.Entities;

namespace MySchool.Domain.IReposatories
{
    public interface IAcademicYearRepository : IGenericRepository<AcademicYear>
    {
        Task<AcademicYear?> GetCurrentYearAsync();
        Task<AcademicYear?> GetYearWithSemestersAsync(Guid id);
    }

    public interface ISemesterRepository : IGenericRepository<Semester>
    {
        Task<IEnumerable<Semester>> GetByAcademicYearIdAsync(Guid academicYearId);
        Task<Semester?> GetCurrentSemesterAsync();
    }
}
