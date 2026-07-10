using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetAttendanceDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid ClassRoomId { get; set; }
        public string? ClassRoomName { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public Guid? CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        public string? Note { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }


    }
}
