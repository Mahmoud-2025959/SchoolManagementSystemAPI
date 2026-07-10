using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IConversationRepository :IGenericRepository<Conversation>
    {
        Task<IEnumerable<Conversation>> GetByUserIdAsync(Guid userId);
        Task<Conversation?> GetBetweenUsersAsync(Guid user1Id, Guid user2Id);
    }
}
