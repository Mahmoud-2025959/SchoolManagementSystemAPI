using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class AssignmentSubmissionDto
    {
        public Guid Id { get; set; }   
        public string? Title { get; set; } = string.Empty;
        public DateTime? SubmissionDate { get; set; }
        public Double? Grade { get; set; } 
        public string? FilePath { get; set; } = string.Empty;
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }
        public Guid CreatedById { get; set; }

    }
}
