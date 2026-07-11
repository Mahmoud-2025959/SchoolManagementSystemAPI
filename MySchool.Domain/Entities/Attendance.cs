using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Attendance : BaseEntity
    {
        [ForeignKey("ClassRoomId")]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }

        [ForeignKey("StudentId")]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        [ForeignKey("CreatedById")]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        public string? Note { get; set; }
        public bool IsPresent { get; set; }
        public DateTime AttendanceDate { get; set; }
    }
}
