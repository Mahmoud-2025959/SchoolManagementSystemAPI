using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Messages;

public class CreateMessageCommandHandler
    : IRequestHandler<CreateMessageCommand, GetMessageDto>
{
    private readonly IMessageService _messageService;

    public CreateMessageCommandHandler(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public async Task<GetMessageDto> Handle(
        CreateMessageCommand request,
        CancellationToken cancellationToken)
    {
        return await _messageService.AddAsync(request.Dto);
    }
}
