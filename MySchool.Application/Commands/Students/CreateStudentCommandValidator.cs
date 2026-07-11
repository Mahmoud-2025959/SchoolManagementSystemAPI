using FluentValidation;
using MySchool.Application.Common.Constants;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Students;

public class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
{
    public CreateStudentCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.FullName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.Dto.ClassRoomId)
            .NotEmpty().WithMessage(ValidationMessages.ClassRoomIdRequired);

        RuleFor(x => x.Dto.Gender)
            .NotEmpty().WithMessage(ValidationMessages.GenderRequired);

        RuleFor(x => x.Dto.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.PhoneNumberRequired)
            .MaximumLength(15).WithMessage(ValidationMessages.PhoneNumberMaxLength);
    }
}
