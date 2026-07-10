using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetTimeTableDto
    {
        public Guid Id { get; set; }
        public DayOfWeek Day { get; set; }
        public string? ClassRoomName { get; set; }
        public string? SubjectName { get; set; }
        public string? TeacherName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsBreak { get; set; }
        public Guid ClassRoomId { get; internal set; }
        public Guid SubjectId { get; internal set; }
        public Guid? CreatedById { get; internal set; }
        public string ? CreatedByName { get; set; }
    }
}
