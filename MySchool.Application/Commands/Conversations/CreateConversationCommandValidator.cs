using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Conversations;

public class CreateConversationCommandValidator : AbstractValidator<CreateConversationCommand>
{
    public CreateConversationCommandValidator()
    {
        RuleFor(x => x.Dto.Participant1Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Participant2Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.CreatedBy)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);
    }
}
