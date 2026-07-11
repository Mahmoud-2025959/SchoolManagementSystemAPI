using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Messages;

public class GetAllMessagesQueryHandler
    : IRequestHandler<GetAllMessagesQuery, IEnumerable<GetMessageDto>>
{
    private readonly IMessageService _messageService;

    public GetAllMessagesQueryHandler(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public async Task<IEnumerable<GetMessageDto>> Handle(
        GetAllMessagesQuery request,
        CancellationToken cancellationToken)
    {
        return await _messageService.GetByConversationIdAsync(request.ConversationId);
    }
}
