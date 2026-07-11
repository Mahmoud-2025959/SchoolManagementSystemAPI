using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Conversations;

public class GetConversationByIdQueryHandler
    : IRequestHandler<GetConversationByIdQuery, GetConversationDto?>
{
    private readonly IConversationService _conversationService;

    public GetConversationByIdQueryHandler(IConversationService conversationService)
    {
        _conversationService = conversationService;
    }

    public async Task<GetConversationDto?> Handle(
        GetConversationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var conversations = await _conversationService.GetByUserIdAsync(request.UserId);
        return conversations.FirstOrDefault(c => c.Id == request.Id);
    }
}
