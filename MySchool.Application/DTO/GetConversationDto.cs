using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetConversationDto
    {
        public Guid Id { get; set; }
        public Guid Participant1Id { get; set; }
        public string Participant1Name { get; set; }
        public Guid Participant2Id { get; set; }
        public string Participant2Name { get; set; }
        public DateTime Created_at { get; set; }
    }
}
