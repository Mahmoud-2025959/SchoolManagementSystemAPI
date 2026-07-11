using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Messages;

public class GetMessageByIdQueryHandler
    : IRequestHandler<GetMessageByIdQuery, GetMessageDto?>
{
    private readonly IMessageService _messageService;

    public GetMessageByIdQueryHandler(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public async Task<GetMessageDto?> Handle(
        GetMessageByIdQuery request,
        CancellationToken cancellationToken)
    {
        var messages = await _messageService.GetByConversationIdAsync(request.ConversationId);
        return messages.FirstOrDefault(m => m.Id == request.Id);
    }
}
