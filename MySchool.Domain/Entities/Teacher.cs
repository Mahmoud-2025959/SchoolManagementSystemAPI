using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySchool.Domain.Entities
{
    public class Teacher
    {
        public Guid Id { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; }

        [Required, MaxLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required, MaxLength(10)]
        public Guid Gender { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public ICollection<Assigment> Assignments { get; set; } = new List<Assigment>();
        public ICollection<TimeTable> Timetables { get; set; } = new List<TimeTable>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
    }
}
