using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Users;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Dto.UserName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage(ValidationMessages.EmailRequired)
            .EmailAddress().WithMessage(ValidationMessages.ValidEmailRequired);

        RuleFor(x => x.Dto.PasswordHash)
            .NotEmpty().WithMessage(ValidationMessages.PasswordRequired)
            .MinimumLength(6).WithMessage(ValidationMessages.PasswordMinLength);

        RuleFor(x => x.Dto.Role)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x.Dto.Gender)
            .NotEmpty().WithMessage(ValidationMessages.GenderRequired);

        RuleFor(x => x.Dto.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.PhoneNumberRequired)
            .MaximumLength(15).WithMessage(ValidationMessages.PhoneNumberMaxLength);
    }
}
