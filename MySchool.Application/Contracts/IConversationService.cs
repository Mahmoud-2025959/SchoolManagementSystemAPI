using MySchool.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IConversationService
    {
        Task<GetConversationDto> AddAsync(CreateConversationDto dto);
        Task<IEnumerable<GetConversationDto>> GetByUserIdAsync(Guid userId);
        Task<bool> DeleteAsync(Guid id);
    }
}
