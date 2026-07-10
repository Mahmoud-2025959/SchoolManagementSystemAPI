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
    public class ConversationRepository : GenericRepository<Conversation>, IConversationRepository
    {
        private readonly ILogger<GenericRepository<Conversation>> _logger;

        public ConversationRepository(AppDbContext context, ILogger<GenericRepository<Conversation>> logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<Conversation?> GetBetweenUsersAsync(Guid user1Id, Guid user2Id)
        {
            _logger.LogInformation($"Fetching conversation between user ID {user1Id} and user ID {user2Id}");
            return await _context.Conversations
                .Where(c => (c.UserOneId == user1Id && c.UserTwoId == user2Id) ||
                            (c.UserOneId == user2Id && c.UserTwoId == user1Id))
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Conversation>> GetByUserIdAsync(Guid userId)
        {
            _logger.LogInformation($"Fetching conversations for user ID {userId}");
            return await _context.Conversations
                .Where(c => c.UserOneId == userId || c.UserTwoId == userId)
                .ToListAsync();
        }
    }
}
