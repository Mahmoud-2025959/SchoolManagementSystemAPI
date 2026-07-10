using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySchool.Domain.Entities
{
    public class TimeTable
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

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

        // ✅ علاقة المدرّس (اللي أنشأ الجدول)
        [ForeignKey(nameof(CreatedBy))]
        public Guid? CreatedById { get; set; }
        public Teacher? CreatedBy { get; set; }
        public DateTime Updated_at { get; set; }
    }
}
