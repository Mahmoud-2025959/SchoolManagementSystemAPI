using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateTimeTableDto
    {
        //public int Id { get; set; }
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsBreak { get; set; }
        public Guid ClassRoomId { get; set; }
        public Guid SubjectId { get; set; }
        public Guid? CreatedById { get; set; }
    }
}
