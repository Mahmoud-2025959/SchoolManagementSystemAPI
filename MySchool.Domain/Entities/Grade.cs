using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Grade : BaseEntity
    {
        [Range(0, 100)]
        public float Mark { get; set; }

        public bool IsMidterm { get; set; }

        [Range(1, 2, ErrorMessage = "Term number must be either 1 or 2.")]
        public int TermNumber { get; set; }

        [Required]
        [ForeignKey(nameof(Subject))]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        [Required]
        [ForeignKey(nameof(Student))]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        [ForeignKey(nameof(Teacher))]
        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
    }
}
