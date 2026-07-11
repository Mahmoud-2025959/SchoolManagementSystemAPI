using Microsoft.EntityFrameworkCore;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;

namespace MySchool.Application.Contracts
{
    public interface IAcademicYearService
    {
        Task<IEnumerable<AcademicYearDto>> GetAllAsync();
        Task<AcademicYearDto?> GetByIdAsync(Guid id);
        Task<AcademicYearDto?> GetCurrentAsync();
        Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto);
        Task<AcademicYearDto?> UpdateAsync(Guid id, UpdateAcademicYearDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<SemesterDto> CreateSemesterAsync(CreateSemesterDto dto);
        Task<SemesterDto?> UpdateSemesterAsync(Guid id, UpdateSemesterDto dto);
    }
}
