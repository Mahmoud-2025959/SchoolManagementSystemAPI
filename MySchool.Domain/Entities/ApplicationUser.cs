using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public DateTime? dateofbirth { get; set; }
        public string? address { get; set; }
        public string? city { get; set; }
        public string? country { get; set; }
        public string? profilepictureurl { get; set; }
        public string Role { get; set; }
 
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string NationalId { get; set; }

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
        public ICollection<Guardian> Guardians { get; set; } = new HashSet<Guardian>();
        public ICollection<Announcement> Announcements { get; set; }
        public ICollection<UserSession> Sessions { get; set; }
        public ICollection<ClassRoom> ClassRoomes { get; set; }
        public ICollection<Conversation> ConversationsAsUserOne { get; set; } = new List<Conversation>();
        public ICollection<Conversation> ConversationsAsUserTwo { get; set; } = new List<Conversation>();

        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public DateTime RequestedDeleteAt { get; set; }
    }
}
