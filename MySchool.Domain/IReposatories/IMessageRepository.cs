using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IMessageRepository : IGenericRepository<Message>
    {
        Task<IEnumerable<Message>> GetByConversationIdAsync(Guid conversationId);
        Task<IEnumerable<Message>> GetUnreadMessagesByUserAsync(Guid userId);
    }
}
