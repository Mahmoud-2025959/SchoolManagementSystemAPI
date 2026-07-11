using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class GradeRecord : BaseEntity
    {
        [Range(0, 100)]
        public double Mark { get; set; }

        public bool IsPass { get; set; }

        [Range(1, 2)]
        public int TermNumber { get; set; }

        [Required]
        public Guid CreatedById { get; set; }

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
