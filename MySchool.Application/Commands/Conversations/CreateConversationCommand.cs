using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Conversations;

public record CreateConversationCommand(
    CreateConversationDto Dto
) : IRequest<GetConversationDto>;
