using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> GetByIdAsync(Guid id);
        Task<IEnumerable<EnrollmentDto>> GetAllAsync();
        Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(Guid studentId);
        Task<IEnumerable<EnrollmentDto>> GetByClassRoomIdAsync(Guid classRoomId);
        Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto createDto);
        Task<EnrollmentDto> UpdateAsync(Guid id, UpdateEnrollmentDto updateDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
