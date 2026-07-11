using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Student : BaseEntity
    {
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
    }
}
