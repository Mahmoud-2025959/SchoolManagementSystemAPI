using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySchool.Domain.Entities
{
    public class Guardian
    {
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Required]
        [ForeignKey(nameof(GuardianUser))]
        public Guid GuardianUserId { get; set; }
        public ApplicationUser GuardianUser { get; set; }

        [Required]
        [ForeignKey(nameof(Student))]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public bool IsPrimaryGuardian { get; set; } = false;  
    }
}
