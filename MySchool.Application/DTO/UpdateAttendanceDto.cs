using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateAttendanceDto
    {
        public string? Note { get; set; }
        // لو حابب تسمح بتغيير الـ ClassRoom أو Student:
        public bool IsPresent { get; set; }

        public Guid? ClassRoomId { get; set; }
        public Guid? StudentId { get; set; }

        public Guid? CreatedById { get; set; }

    }
}
