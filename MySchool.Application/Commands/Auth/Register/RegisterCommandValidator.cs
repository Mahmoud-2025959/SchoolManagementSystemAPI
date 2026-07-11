using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Auth.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(ValidationMessages.EmailRequired)
            .EmailAddress().WithMessage(ValidationMessages.ValidEmailRequired);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(ValidationMessages.PasswordRequired)
            .MinimumLength(6).WithMessage(ValidationMessages.PasswordMinLength);

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage(ValidationMessages.ConfirmPasswordRequired)
            .Equal(x => x.Password).WithMessage(ValidationMessages.PasswordsNotMatch);

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage(ValidationMessages.GenderRequired);

        RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);
    }
}
