using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateStudentDTO
    {
        //public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public Guid ClassRoomId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;

        public IEnumerable<AssignmentSubmissionDto> AssignmentSubmissions { get; set; }
                   = new List<AssignmentSubmissionDto>();
    }
}