using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class ClassRoom : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        public string GradeLevel { get; set; } = string.Empty;

        [ForeignKey(nameof(ClassTeacher))]
        public Guid? ClassTeacherId { get; set; }
        public Teacher? ClassTeacher { get; set; }

        [ForeignKey(nameof(Subject))]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<TimeTable> Timetables { get; set; } = new List<TimeTable>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Assigment> Assignments { get; set; } = new List<Assigment>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();

        [Column(TypeName = "decimal(5,2)")]
        public decimal Grade { get; set; }
    }
}
