using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    public class MessageRepository : GenericRepository<Message>, IMessageRepository
    {
        private readonly ILogger<GenericRepository<Message>> _logger;

        public MessageRepository(AppDbContext context, ILogger<GenericRepository<Message>> logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<Message>> GetByConversationIdAsync(Guid conversationId)
        {
            var messages = await _context.Messages
                .Where(m => m.ConversationId == conversationId)
                .ToListAsync();
            return messages;
        }

        public async Task<IEnumerable<Message>> GetUnreadMessagesByUserAsync(Guid userId)
        {
            var messages =await _context.Messages
                .Where(m => m.ConversationId == userId && !m.IsRead)
                .ToListAsync();
            return messages;
        }
    }
}
