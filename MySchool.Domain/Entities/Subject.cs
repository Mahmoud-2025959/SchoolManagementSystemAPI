using System.ComponentModel.DataAnnotations;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Subject : BaseEntity
    {
        [Required, MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public ICollection<Assigment> Assignments { get; set; } = new List<Assigment>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
        public ICollection<TimeTable> Timetables { get; set; } = new List<TimeTable>();
        public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
    }
}
