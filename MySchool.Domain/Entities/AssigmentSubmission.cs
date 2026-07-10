using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class AssigmentSubmission
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }

        // ملف مرفق 
        public string? FilePath { get; set; } = string.Empty;

        // العنوان (لو عايز تميز الواجب)
        public string? Title { get; set; }

        // تاريخ التسليم
        public DateTime? SubmissionDate { get; set; }

        // الدرجة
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
        public string ?Comments { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    
}
