using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Fee
    {
        public Guid Id { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime? Updated_at { get; set; }
        public bool IsPaid { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal PaidAmount { get; set; }
        public DateTime? PaidDate { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]

        [ForeignKey(nameof(Student))]
        public Guid studentId { get; set; }
        public Student student { get; set; }

        [Required]
        [ForeignKey(nameof(CreatedBy))]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }
    }
}
