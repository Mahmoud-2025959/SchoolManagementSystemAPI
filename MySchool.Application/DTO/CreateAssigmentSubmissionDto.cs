using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateAssigmentSubmissionDto
    {
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }
        public string? FileUrl { get; set; }
        public double? Grade { get; set; }
        public string? Feedback { get; set; }
        public Guid CreatedById { get; set; }
        public string? Comments { get; internal set; }
    }
}
