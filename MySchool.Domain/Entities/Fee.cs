using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Fee : BaseEntity
    {
        public bool IsPaid { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal PaidAmount { get; set; }

        public DateTime? PaidDate { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [ForeignKey(nameof(Student))]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        [ForeignKey(nameof(CreatedBy))]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }
    }
}
