using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IStudentService
    {
        //Task<IEnumerable<StudentDto>> GetStudentsByNameAsync(string name);
        //Task<IEnumerable<StudentDto>> GetStudentsByClassRoomIdAsync(int classRoomId);
        //Task<bool> HasUnpaidFeesAsync(int studentId);
        //Task<StudentDto?> GetStudentWithDetailsAsync(int id);
        //Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        //Task<UpdateStudentDTO> UpdateStudentAsync(int id, UpdateStudentDTO studentDto);
        //Task<bool> DeleteStudentAsync (int id);
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(Guid id,ClaimsPrincipal user);
        Task<IEnumerable<StudentDto>> GetByClassRoomIdAsync(Guid classRoomId,ClaimsPrincipal user);
        Task<IEnumerable<StudentDto>> GetByNameAsync(string name,ClaimsPrincipal user);
        Task<StudentDto> CreateAsync(CreateStudentDto dto, ClaimsPrincipal user);
        Task<StudentDto?> UpdateAsync(Guid Id,UpdateStudentDTO dto,ClaimsPrincipal user);
        Task<bool> DeleteAsync(Guid id, ClaimsPrincipal user);
        Task<bool> HasUnpaidFeesAsync(Guid studentId, ClaimsPrincipal user);
    }
}
