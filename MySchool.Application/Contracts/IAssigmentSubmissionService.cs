    using MySchool.Application.DTO;
    using MySchool.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;
using System.Security.Claims;
using System.Text;
    using System.Threading.Tasks;

    namespace MySchool.Application.Contracts
    {
        public interface IAssigmentSubmissionService
        {
            Task<IEnumerable<AssigmentSubmission>> GetAllSubmissionsAsync();
            Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByAssignmentIdAsync(Guid assignmentId,ClaimsPrincipal user);
            Task<IEnumerable<AssigmentSubmission>> GetSubmissionsByStudentIdAsync(Guid studentId,ClaimsPrincipal user);
            Task<int> GetSubmissionCountByAssignmentIdAsync(Guid assignmentId,ClaimsPrincipal user);
            Task<int> GetSubmissionCountByStudentIdAsync(Guid studentId, ClaimsPrincipal user);
            Task<int> GetTotalSubmissionCountAsync();
            Task<double> GetAverageGradeByAssignmentIdAsync(Guid assignmentId, ClaimsPrincipal user);
            Task<double> GetAverageGradeByStudentIdAsync(Guid studentId, ClaimsPrincipal user);
            Task<double> GetOverallAverageGradeAsync();
            Task<IEnumerable<GetAssigmentSubmissionDto>> GetAllAsync();
            Task<GetAssigmentSubmissionDto?> GetByIdAsync(Guid id, ClaimsPrincipal user);
            Task<GetAssigmentSubmissionDto> AddAsync(CreateAssigmentSubmissionDto dto,ClaimsPrincipal user);
            Task<GetAssigmentSubmissionDto?> UpdateAsync(Guid id, UpdateAssigmentSubmissionDto dto,ClaimsPrincipal user);
            Task<bool> DeleteAsync(Guid id,ClaimsPrincipal user);
        }
    }
