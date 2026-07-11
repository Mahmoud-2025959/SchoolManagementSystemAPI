using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Auth.ChangePassword
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage(ValidationMessages.IdRequired);

            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage(ValidationMessages.PasswordRequired)
                .MinimumLength(6).WithMessage(ValidationMessages.PasswordMinLength);
        }
    }
}
