using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Conversations;

public record GetAllConversationsQuery(
    Guid UserId
) : IRequest<IEnumerable<GetConversationDto>>;
