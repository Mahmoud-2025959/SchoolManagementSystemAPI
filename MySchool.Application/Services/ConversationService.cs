using Microsoft.AspNetCore.Identity;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IConversationRepository _conversationRepository;
        private readonly IUserService _userservice;
        private readonly IApplicationUserManager _userManager;

        public ConversationService(
            IConversationRepository conversationRepository,
            IUserService userservice,IApplicationUserManager userManager )
        {
            _conversationRepository = conversationRepository;
            _userservice = userservice;
            _userManager = userManager;
        }

        public async Task<GetConversationDto> AddAsync(CreateConversationDto dto)
        {
            // Check if conversation already exists between the two users
            var existing = await _conversationRepository.GetBetweenUsersAsync(dto.Participant1Id, dto.Participant2Id);
            if (existing != null)
                throw new Exception("Conversation already exists between these users.");
            var creator = await _userManager.FindByEmailAsync(dto.CreatedBy);

            var conversation = new Conversation
            {
                UserOneId = dto.Participant1Id,
                UserTwoId = dto.Participant2Id,
                 CreatedBy = creator,
                Created_at = DateTime.UtcNow
            };

            await _conversationRepository.AddAsync(conversation);

            var user1 = await _userservice.GetUserbyId(dto.Participant1Id);
            var user2 = await _userservice.GetUserbyId(dto.Participant2Id);

            return new GetConversationDto
            {
                Id = conversation.Id,
                Participant1Id = conversation.UserOneId,
                Participant1Name = user1?.UserName ?? "Unknown",
                Participant2Id = conversation.UserTwoId,
                Participant2Name = user2?.UserName ?? "Unknown",
                Created_at = conversation.Created_at
            };
        }

        public async Task<IEnumerable<GetConversationDto>> GetByUserIdAsync(Guid userId)
        {
            var conversations = await _conversationRepository.GetByUserIdAsync(userId);
            var result = new List<GetConversationDto>();

            foreach (var conv in conversations)
            {
                var user1 = await _userservice.GetUserbyId(conv.UserOneId);
                var user2 = await _userservice.GetUserbyId(conv.UserTwoId);

                result.Add(new GetConversationDto
                {
                    Id = conv.Id,
                    Participant1Id = conv.UserOneId,
                    Participant1Name = user1?.UserName ?? "Unknown",
                    Participant2Id = conv.UserTwoId,
                    Participant2Name = user2?.UserName ?? "Unknown",
                    Created_at = conv.Created_at
                });
            }

            return result;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var conversation = await _conversationRepository.GetByIdAsync(id);
            if (conversation == null)
                return false;

            await _conversationRepository.RemoveAsync(conversation);
            return true;
        }
    }
}
