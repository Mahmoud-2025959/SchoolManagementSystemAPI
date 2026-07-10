using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateConversationDto
    {
        public Guid Participant1Id { get; set; }
        public Guid Participant2Id { get; set; }
        public string CreatedBy { get; set; }
    }
}
