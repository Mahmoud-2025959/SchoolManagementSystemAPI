using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class GradeRecord
    {
        public Guid Id { get; set; }

        [Range(0, 100)]
        public double Mark { get; set; }

        public bool IsPass { get; set; }

        [Range(1, 2)]
        public int TermNumber { get; set; }

        [Required]
        public Guid CreatedById { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 🔗 العلاقات

        [Required]
        [ForeignKey(nameof(Subject))]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        [Required]
        [ForeignKey(nameof(Grade))]
        public Guid GradeId { get; set; }
        public Grade Grade { get; set; }

        [Required]
        [ForeignKey(nameof(Student))]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public Guid? CreatedByUserId { get; set; }
        public ApplicationUser? CreatedBy { get; set; }

    }
}
