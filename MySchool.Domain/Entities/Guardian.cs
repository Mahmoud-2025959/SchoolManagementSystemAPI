using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Guardian : BaseEntity
    {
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
