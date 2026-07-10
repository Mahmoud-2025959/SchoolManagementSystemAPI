using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateMessageDto
    {
        public Guid SenderId { get; set; }
        public Guid ConversationId { get; set; }
        public string Content { get; set; }
    }
}
