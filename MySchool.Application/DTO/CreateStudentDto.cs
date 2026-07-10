using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateStudentDto
    {
        public string FullName { get; set; } = string.Empty;
        public Guid ClassRoomId { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public IEnumerable<AssignmentSubmissionDto> AssignmentSubmissions { get; set; }
            = new List<AssignmentSubmissionDto>();
    }
}
