using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Conversations;

public class CreateConversationCommandHandler
    : IRequestHandler<CreateConversationCommand, GetConversationDto>
{
    private readonly IConversationService _conversationService;

    public CreateConversationCommandHandler(IConversationService conversationService)
    {
        _conversationService = conversationService;
    }

    public async Task<GetConversationDto> Handle(
        CreateConversationCommand request,
        CancellationToken cancellationToken)
    {
        return await _conversationService.AddAsync(request.Dto);
    }
}
