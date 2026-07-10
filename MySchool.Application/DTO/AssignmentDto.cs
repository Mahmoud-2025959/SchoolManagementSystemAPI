using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class AssignmentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; }
        public Guid SubjectId { get; set; }
        public Guid ClassRoomId { get; set; }
        public Guid CreatedById { get; set; }
        public string ? CreatedByName { get; set; }
        public IEnumerable<AssignmentSubmissionDto>? Submissions { get; set; }
    }
}
