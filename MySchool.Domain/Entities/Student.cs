using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; set; }

        [Required, MaxLength(200)]
        public string FullName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DOB { get; set; } = DateTime.Now;

        [Required, MaxLength(10)]
        public string Gender { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(15)]
        public string? PhoneNumber { get; set; }

        public ICollection<AssigmentSubmission> AssignmentSubmissions { get; set; } = new List<AssigmentSubmission>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();

        [ForeignKey(nameof(ClassRoom))]
        public Guid? ClassRoomId { get; set; }
        public ClassRoom? ClassRoom { get; set; }

       
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
