using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Attendance
    {
        public Guid Id { get; set; }
        public DateTime Created_at { get; set; }

        [ForeignKey("ClassRoomId")]
        [Display(Name = "ClassRoom")]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }

        [ForeignKey("StudentId")]
        [Display(Name = "Student")]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        [ForeignKey("CreatedById")]
        [Display(Name = "CreatedBy")]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        public string? Note { get; set; }
        public bool IsPresent { get; set; }  // 🟢 الحالة: حاضر / غائب
        public DateTime AttendanceDate { get; set; }
    }
}
