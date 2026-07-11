using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Enrollments;

public class CreateEnrollmentCommandValidator : AbstractValidator<CreateEnrollmentCommand>
{
    public CreateEnrollmentCommandValidator()
    {
        RuleFor(x => x.Dto.ClassRoomId)
            .NotEmpty().WithMessage(ValidationMessages.ClassRoomIdRequired);

        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);
    }
}
