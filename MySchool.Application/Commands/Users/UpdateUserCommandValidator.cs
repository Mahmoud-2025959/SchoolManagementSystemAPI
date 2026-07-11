using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Users;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.UserName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage(ValidationMessages.EmailRequired)
            .EmailAddress().WithMessage(ValidationMessages.ValidEmailRequired);

        RuleFor(x => x.Dto.Role)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x.Dto.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.PhoneNumberRequired)
            .MaximumLength(15).WithMessage(ValidationMessages.PhoneNumberMaxLength);
    }
}
