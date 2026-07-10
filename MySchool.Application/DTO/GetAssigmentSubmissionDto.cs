using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetAssigmentSubmissionDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string? AssignmentTitle { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public double? Grade { get; set; }
        public string? Feedback { get; set; }
        public string? FileUrl { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public string? Comments { get; internal set; }
        public DateTime CreatedAt { get; internal set; }
        public string? CreatedBy { get;  set; }
    }
}
