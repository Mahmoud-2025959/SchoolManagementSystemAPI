using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Messages;

public record GetMessageByIdQuery(
    Guid ConversationId,
    Guid Id
) : IRequest<GetMessageDto?>;
