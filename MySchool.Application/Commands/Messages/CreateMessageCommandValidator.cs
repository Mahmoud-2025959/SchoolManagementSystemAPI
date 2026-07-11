using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Messages;

public class CreateMessageCommandValidator : AbstractValidator<CreateMessageCommand>
{
    public CreateMessageCommandValidator()
    {
        RuleFor(x => x.Dto.SenderId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.ConversationId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Content)
            .NotEmpty().WithMessage(ValidationMessages.ContentRequired);
    }
}
