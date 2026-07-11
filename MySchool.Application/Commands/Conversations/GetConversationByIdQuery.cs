using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Conversations;

public record GetConversationByIdQuery(
    Guid UserId,
    Guid Id
) : IRequest<GetConversationDto?>;
