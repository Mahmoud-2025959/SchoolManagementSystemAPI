using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Conversations;

public class GetAllConversationsQueryHandler
    : IRequestHandler<GetAllConversationsQuery, IEnumerable<GetConversationDto>>
{
    private readonly IConversationService _conversationService;

    public GetAllConversationsQueryHandler(IConversationService conversationService)
    {
        _conversationService = conversationService;
    }

    public async Task<IEnumerable<GetConversationDto>> Handle(
        GetAllConversationsQuery request,
        CancellationToken cancellationToken)
    {
        return await _conversationService.GetByUserIdAsync(request.UserId);
    }
}
