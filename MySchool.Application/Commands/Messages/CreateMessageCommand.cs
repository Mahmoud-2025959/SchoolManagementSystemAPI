using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Messages;

public record CreateMessageCommand(
    CreateMessageDto Dto
) : IRequest<GetMessageDto>;
