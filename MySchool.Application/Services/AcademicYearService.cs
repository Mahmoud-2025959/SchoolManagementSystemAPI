using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;

namespace MySchool.Application.Services
{
    public class AcademicYearService : IAcademicYearService
    {
        private readonly IAcademicYearRepository _yearRepo;
        private readonly ISemesterRepository _semesterRepo;

        public AcademicYearService(IAcademicYearRepository yearRepo, ISemesterRepository semesterRepo)
        {
            _yearRepo = yearRepo;
            _semesterRepo = semesterRepo;
        }

        public async Task<IEnumerable<AcademicYearDto>> GetAllAsync()
        {
            var years = await _yearRepo.GetAllAsync();
            return years.Select(MapToDto);
        }

        public async Task<AcademicYearDto?> GetByIdAsync(Guid id)
        {
            var year = await _yearRepo.GetYearWithSemestersAsync(id);
            return year == null ? null : MapToDto(year);
        }

        public async Task<AcademicYearDto?> GetCurrentAsync()
        {
            var year = await _yearRepo.GetCurrentYearAsync();
            return year == null ? null : MapToDto(year);
        }

        public async Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto)
        {
            var year = new AcademicYear
            {
                Name = dto.Name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsCurrent = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _yearRepo.AddAsync(year);
            await _yearRepo.SaveChangesAsync();
            return MapToDto(year);
        }

        public async Task<AcademicYearDto?> UpdateAsync(Guid id, UpdateAcademicYearDto dto)
        {
            var year = await _yearRepo.GetByIdAsync(id);
            if (year == null) return null;

            year.Name = dto.Name;
            year.StartDate = dto.StartDate;
            year.EndDate = dto.EndDate;
            year.IsCurrent = dto.IsCurrent;
            year.UpdatedAt = DateTime.UtcNow;

            if (dto.IsCurrent)
            {
                var allYears = await _yearRepo.GetAllAsync();
                foreach (var y in allYears.Where(y => y.Id != id))
                {
                    y.IsCurrent = false;
                    y.UpdatedAt = DateTime.UtcNow;
                    await _yearRepo.UpdateAsync(y);
                }
            }

            await _yearRepo.UpdateAsync(year);
            await _yearRepo.SaveChangesAsync();
            return MapToDto(year);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var year = await _yearRepo.GetByIdAsync(id);
            if (year == null) return false;

            await _yearRepo.RemoveAsync(year);
            await _yearRepo.SaveChangesAsync();
            return true;
        }

        public async Task<SemesterDto> CreateSemesterAsync(CreateSemesterDto dto)
        {
            var semester = new Semester
            {
                Name = dto.Name,
                TermNumber = dto.TermNumber,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                AcademicYearId = dto.AcademicYearId,
                IsCurrent = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _semesterRepo.AddAsync(semester);
            await _semesterRepo.SaveChangesAsync();
            return new SemesterDto
            {
                Id = semester.Id,
                Name = semester.Name,
                TermNumber = semester.TermNumber,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate,
                IsCurrent = semester.IsCurrent,
                AcademicYearId = semester.AcademicYearId
            };
        }

        public async Task<SemesterDto?> UpdateSemesterAsync(Guid id, UpdateSemesterDto dto)
        {
            var semester = await _semesterRepo.GetByIdAsync(id);
            if (semester == null) return null;

            semester.Name = dto.Name;
            semester.TermNumber = dto.TermNumber;
            semester.StartDate = dto.StartDate;
            semester.EndDate = dto.EndDate;
            semester.IsCurrent = dto.IsCurrent;
            semester.UpdatedAt = DateTime.UtcNow;

            if (dto.IsCurrent)
            {
                var allSemesters = await _semesterRepo.GetAllAsync();
                foreach (var s in allSemesters.Where(s => s.Id != id))
                {
                    s.IsCurrent = false;
                    s.UpdatedAt = DateTime.UtcNow;
                    await _semesterRepo.UpdateAsync(s);
                }
            }

            await _semesterRepo.UpdateAsync(semester);
            await _semesterRepo.SaveChangesAsync();
            return new SemesterDto
            {
                Id = semester.Id,
                Name = semester.Name,
                TermNumber = semester.TermNumber,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate,
                IsCurrent = semester.IsCurrent,
                AcademicYearId = semester.AcademicYearId
            };
        }

        private static AcademicYearDto MapToDto(AcademicYear year) => new()
        {
            Id = year.Id,
            Name = year.Name,
            StartDate = year.StartDate,
            EndDate = year.EndDate,
            IsCurrent = year.IsCurrent,
            Semesters = year.Semesters?.Select(s => new SemesterDto
            {
                Id = s.Id,
                Name = s.Name,
                TermNumber = s.TermNumber,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsCurrent = s.IsCurrent,
                AcademicYearId = s.AcademicYearId
            }).ToList() ?? new List<SemesterDto>()
        };
    }
}
