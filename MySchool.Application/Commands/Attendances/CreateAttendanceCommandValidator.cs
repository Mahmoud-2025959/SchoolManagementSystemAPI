using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Attendances;

public class CreateAttendanceCommandValidator : AbstractValidator<CreateAttendanceCommand>
{
    public CreateAttendanceCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.ClassRoomId)
            .NotEmpty().WithMessage(ValidationMessages.ClassRoomIdRequired);

        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);

        RuleFor(x => x.Dto.AttendanceDate)
            .NotEmpty().WithMessage(ValidationMessages.AttendanceDateRequired);
    }
}
