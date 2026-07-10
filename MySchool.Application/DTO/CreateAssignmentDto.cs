using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateAssignmentDto
    {
        public string Title { get; set; }
        public string FilePath { get; set; }
        public DateTime Deadline { get; set; }
        public Guid SubjectId { get; set; }
        public Guid ClassRoomId { get; set; }
        public Guid CreatedById { get; set; }
    }
}
