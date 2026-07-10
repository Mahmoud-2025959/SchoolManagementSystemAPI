using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateAssignmentDto
    {
        public string Title { get; set; }
        public string FilePath { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; }
        public Guid SubjectId { get; internal set; }
        public Guid ClassRoomId { get; internal set; }
    }
}
