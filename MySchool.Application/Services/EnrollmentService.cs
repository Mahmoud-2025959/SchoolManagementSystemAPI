using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{

    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        public EnrollmentService(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        private static EnrollmentDto MapToDto(Enrollment e) => new()
        {
            Id = e.Id,
            CreatedAt = e.CreatedAt,
            ClassRoomId = e.ClassRoomId,
            ClassRoomName = e.ClassRoom?.Name,
            StudentId = e.StudentId,
            StudentName = e.Student?.FullName,
            IsActive = e.IsActive
        };

        public async Task<EnrollmentDto> GetByIdAsync(Guid id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            return MapToDto(enrollment);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return enrollments.Select(MapToDto);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(Guid studentId)
        {
            var enrollments = await _enrollmentRepository.GetByStudentIdAsync(studentId);
            return enrollments.Select(MapToDto);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByClassRoomIdAsync(Guid classRoomId)
        {
            var enrollments = await _enrollmentRepository.GetByClassRoomIdAsync(classRoomId);
            return enrollments.Select(MapToDto);
        }

        public async Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto createDto)
        {
            if (await _enrollmentRepository.ExistsAsync(createDto.ClassRoomId, createDto.StudentId))
            {
                throw new InvalidOperationException("Student is already enrolled in this classroom.");
            }

            var enrollment = new Enrollment
            {
                ClassRoomId = createDto.ClassRoomId,
                StudentId = createDto.StudentId,
                IsActive = createDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _enrollmentRepository.AddAsync(enrollment);
            return MapToDto(result);
        }

        public async Task<EnrollmentDto> UpdateAsync(Guid id, UpdateEnrollmentDto updateDto)
        {
            var existingEnrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (existingEnrollment == null)
                throw new KeyNotFoundException($"Enrollment with ID {id} not found.");

            existingEnrollment.ClassRoomId = updateDto.ClassRoomId;
            existingEnrollment.StudentId = updateDto.StudentId;
            existingEnrollment.IsActive = updateDto.IsActive;

            var result = await _enrollmentRepository.UpdateAsync(existingEnrollment);
            return MapToDto(result);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _enrollmentRepository.DeleteAsync(id);
        }
    }
}
