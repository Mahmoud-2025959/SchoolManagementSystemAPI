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
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IUserService _userservice;

        public MessageService(IMessageRepository messageRepository, IUserService userRepository)
        {
            _messageRepository = messageRepository;
            _userservice = userRepository;
        }

        public async Task<GetMessageDto> AddAsync(CreateMessageDto dto)
        {
            var message = new Message
            {
                SenderId = dto.SenderId,
                ConversationId = dto.ConversationId,
                Content = dto.Content,
                SentAt = DateTime.UtcNow
            };

            await _messageRepository.AddAsync(message);

            var sender = await _userservice.GetUserbyId(dto.SenderId);

            return new GetMessageDto
            {
                Id = message.Id,
                Content = message.Content,
                SentAt = message.SentAt,
                IsRead = message.IsRead,
                SenderId = message.SenderId,
                SenderName = sender?.UserName ?? "Unknown"
            };
        }

        public async Task<IEnumerable<GetMessageDto>> GetByConversationIdAsync(Guid conversationId)
        {
            var messages = await _messageRepository.GetByConversationIdAsync(conversationId);
            var result = new List<GetMessageDto>();

            foreach (var msg in messages)
            {
                var sender = await _userservice.GetUserbyId(msg.SenderId);
                result.Add(new GetMessageDto
                {
                    Id = msg.Id,
                    Content = msg.Content,
                    SentAt = msg.SentAt,
                    IsRead = msg.IsRead,
                    SenderId = msg.SenderId,
                    SenderName = sender?.UserName ?? "Unknown"
                });
            }

            return result;
        }

        public async Task<IEnumerable<GetMessageDto>> GetUnreadMessagesByUserAsync(Guid userId)
        {
            var messages = await _messageRepository.GetUnreadMessagesByUserAsync(userId);
            var result = new List<GetMessageDto>();

            foreach (var msg in messages)
            {
                var sender = await _userservice.GetUserbyId(msg.SenderId);
                result.Add(new GetMessageDto
                {
                    Id = msg.Id,
                    Content = msg.Content,
                    SentAt = msg.SentAt,
                    IsRead = msg.IsRead,
                    SenderId = msg.SenderId,
                    SenderName = sender?.UserName ?? "Unknown"
                });
            }

            return result;
        }

        public async Task<bool> MarkAsReadAsync(Guid messageId)
        {
            var msg = await _messageRepository.GetByIdAsync(messageId);
            if (msg == null)
                return false;

            msg.IsRead = true;
            await _messageRepository.UpdateAsync(msg);
            return true;
        }
    }
}

