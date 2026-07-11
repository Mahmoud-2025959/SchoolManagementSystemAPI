using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class TimeTable : BaseEntity
    {
        [Required]
        public DayOfWeek Day { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public bool IsBreak { get; set; } = false;

        [ForeignKey(nameof(ClassRoom))]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }

        [ForeignKey(nameof(Subject))]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public Guid? CreatedById { get; set; }
        public Teacher? CreatedBy { get; set; }
    }
}
