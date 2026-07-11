using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Students;

public class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
{
    public UpdateStudentCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);

        RuleFor(x => x.Dto.FullName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.Dto.ClassRoomId)
            .NotEmpty().WithMessage(ValidationMessages.ClassRoomIdRequired);

        RuleFor(x => x.Dto.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.PhoneNumberRequired)
            .MaximumLength(15).WithMessage(ValidationMessages.PhoneNumberMaxLength);
    }
}
