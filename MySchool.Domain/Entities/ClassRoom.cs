using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace MySchool.Domain.Entities
{
    public class ClassRoom
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public DateTime Created_at { get; set; } = DateTime.UtcNow;
        public DateTime Updated_at { get; set; } = DateTime.UtcNow;

        // ✅ استخدم GradeLevel بدلاً من Grade لو بتحب الاسم أكثر وضوحاً
        public string GradeLevel { get; set; } = string.Empty;

        // ✅ علاقة المعلم مع الفصل
        [ForeignKey(nameof(ClassTeacher))]
        public Guid? ClassTeacherId { get; set; }
        public Teacher? ClassTeacher { get; set; }
        [ForeignKey(nameof(Subject))]
        public Guid subjectId { get; set; }
        public Subject Subject { get; set; }
        // ✅ العلاقات الأخرى
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<TimeTable> Timetables { get; set; } = new List<TimeTable>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Assigment> Assignments { get; set; } = new List<Assigment>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<GradeRecord> GradeRecordes { get; set; } = new List<GradeRecord>();
        [Column(TypeName = "decimal(5,2)")]
        public decimal Grade { get; set; }
    }
}
