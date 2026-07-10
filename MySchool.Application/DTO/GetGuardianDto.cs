using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetGuardianDto
    {
        public Guid Id { get; set; }
        public Guid GuardianUserId { get; set; }
        public Guid StudentId { get; set; }
        public bool IsPrimaryGuardian { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ? GuardianName { get; set; }
        public string ? CreatedBy { get; set; }
        public List<StudentBasicDto> Students { get; set; } = new();
    }
}
