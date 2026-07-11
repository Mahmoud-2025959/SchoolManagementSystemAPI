using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Teachers.CreateTeacher
{
    public class CreateTeacherCommandValidator : AbstractValidator<CreateTeacherCommand>
    {
        public CreateTeacherCommandValidator()
        {
            RuleFor(x => x.Dto.FullName)
                .NotEmpty().WithMessage(ValidationMessages.NameRequired)
                .MaximumLength(150).WithMessage("Full name cannot exceed 150 characters.");

            RuleFor(x => x.Dto.Email)
                .NotEmpty().WithMessage(ValidationMessages.EmailRequired)
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Dto.PhoneNumber)
                .NotEmpty().WithMessage(ValidationMessages.PhoneNumberRequired)
                .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters.");

            RuleFor(x => x.Dto.Gender)
                .NotEmpty().WithMessage("Gender is required.");
        }
    }
}
