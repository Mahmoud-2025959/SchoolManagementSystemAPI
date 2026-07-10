using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateGuardianDto
    {
        public Guid GuardianUserId { get; set; }
        public Guid StudentId { get; set; }
        public bool IsPrimaryGuardian { get; set; }
    }
}
