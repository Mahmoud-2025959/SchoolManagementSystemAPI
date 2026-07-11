using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Messages;

public record GetAllMessagesQuery(
    Guid ConversationId
) : IRequest<IEnumerable<GetMessageDto>>;
