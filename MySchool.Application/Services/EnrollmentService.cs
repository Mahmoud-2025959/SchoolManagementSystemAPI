using AutoMapper;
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
        private readonly IMapper _mapper;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository, IMapper mapper)
        {
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
        }

        public async Task<EnrollmentDto> GetByIdAsync(Guid id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            return _mapper.Map<EnrollmentDto>(enrollment);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(Guid studentId)
        {
            var enrollments = await _enrollmentRepository.GetByStudentIdAsync(studentId);
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByClassRoomIdAsync(Guid classRoomId)
        {
            var enrollments = await _enrollmentRepository.GetByClassRoomIdAsync(classRoomId);
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto createDto)
        {
            // Check if enrollment already exists
            if (await _enrollmentRepository.ExistsAsync(createDto.ClassRoomId, createDto.StudentId))
            {
                throw new InvalidOperationException("Student is already enrolled in this classroom.");
            }

            var enrollment = _mapper.Map<Enrollment>(createDto);
            enrollment.CreatedAt = DateTime.UtcNow;

            var result = await _enrollmentRepository.AddAsync(enrollment);
            return _mapper.Map<EnrollmentDto>(result);
        }

        public async Task<EnrollmentDto> UpdateAsync(Guid id, UpdateEnrollmentDto updateDto)
        {
            var existingEnrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (existingEnrollment == null)
                throw new KeyNotFoundException($"Enrollment with ID {id} not found.");

            _mapper.Map(updateDto, existingEnrollment);

            var result = await _enrollmentRepository.UpdateAsync(existingEnrollment);
            return _mapper.Map<EnrollmentDto>(result);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _enrollmentRepository.DeleteAsync(id);
        }
    }
}
