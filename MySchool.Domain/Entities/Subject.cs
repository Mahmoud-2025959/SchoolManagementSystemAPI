using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MySchool.Domain.Entities
{
    public class Subject
    {
        public Guid Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

       
        public ICollection<Assigment> Assignments { get; set; } = new List<Assigment>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
        public ICollection<TimeTable> Timetables { get; set; } = new List<TimeTable>();
        public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }
    }
}
