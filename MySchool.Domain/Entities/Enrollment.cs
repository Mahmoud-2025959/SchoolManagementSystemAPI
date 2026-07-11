using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        [Required]
        [ForeignKey("ClassRoomId")]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }

        [Required]
        [ForeignKey("StudentId")]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
