using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class AssigmentSubmission : BaseEntity
    {
        public string? FilePath { get; set; } = string.Empty;

        public string? Title { get; set; }

        public DateTime? SubmissionDate { get; set; }

        public double? Grade { get; set; }

        [ForeignKey("AssignmentId")]
        public Guid AssignmentId { get; set; }
        public Assigment Assignment { get; set; }

        [ForeignKey("StudentId")]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        [ForeignKey("CreatedById")]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        public string? Feedback { get; set; }
        public string? Comments { get; set; }
    }
}
