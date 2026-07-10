using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IMessageService
    {
        Task<GetMessageDto> AddAsync(CreateMessageDto dto);
        Task<IEnumerable<GetMessageDto>> GetByConversationIdAsync(Guid conversationId);
        Task<IEnumerable<GetMessageDto>> GetUnreadMessagesByUserAsync(Guid userId);
        Task<bool> MarkAsReadAsync(Guid messageId);
    }
}
