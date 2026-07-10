using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace MySchool.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string NationalId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastActiveTime { get; set; }


        public ICollection<Assigment> CreatedAssignments { get; set; }
        public ICollection<AssigmentSubmission> Submissions { get; set; }
        //public ICollection<Grade> Grades { get; set; }
        public ICollection<Grade> CreatedGrades { get; set; }
        public ICollection<TimeTable> Timetables { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
        public ICollection<Fee> Fees { get; set; }
        public ICollection<Guardian> Guardians { get; set; }
        public ICollection<Guardian> StudentsGuardians { get; set; }
        public ICollection<Announcement> Announcements { get; set; }
        public ICollection<UserSession> Sessions { get; set; }
        public ICollection<ClassRoom> ClassRoomes { get; set; }    
        public ICollection<Message> Messages { get; set; }
    }
}
