using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Guardians;

public class CreateGuardianCommandValidator : AbstractValidator<CreateGuardianCommand>
{
    public CreateGuardianCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.GuardianUserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);
    }
}
