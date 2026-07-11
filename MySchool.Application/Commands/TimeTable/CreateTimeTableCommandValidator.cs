using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.TimeTable;

public class CreateTimeTableCommandValidator : AbstractValidator<CreateTimeTableCommand>
{
    public CreateTimeTableCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.ClassRoomId)
            .NotEmpty().WithMessage(ValidationMessages.ClassRoomIdRequired);

        RuleFor(x => x.Dto.SubjectId)
            .NotEmpty().WithMessage(ValidationMessages.SubjectIdRequired);

        RuleFor(x => x.Dto.StartTime)
            .LessThan(x => x.Dto.EndTime).WithMessage("Start time must be before end time.");
    }
}
