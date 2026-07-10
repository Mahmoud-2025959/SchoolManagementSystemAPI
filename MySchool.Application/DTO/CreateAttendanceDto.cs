using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateAttendanceDto
    {
        public Guid ClassRoomId { get; set; }
        public Guid StudentId { get; set; }
        public string? Note { get; set; }
        public Guid CreatedById { get; set; } // افترض int كما في entity
        public DateTime? CreatedAt { get; set; } // optional - لو مش محطوط هنستخدم DateTime.UtcNow
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }


    }
}
