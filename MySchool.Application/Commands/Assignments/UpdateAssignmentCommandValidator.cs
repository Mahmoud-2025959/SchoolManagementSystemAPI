using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Assignments;

public class UpdateAssignmentCommandValidator : AbstractValidator<UpdateAssignmentCommand>
{
    public UpdateAssignmentCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.TitleMaxLength);

        RuleFor(x => x.Dto.FilePath)
            .NotEmpty().WithMessage(ValidationMessages.FilePathRequired);

        RuleFor(x => x.Dto.Deadline)
            .NotEmpty().WithMessage(ValidationMessages.DeadlineRequired);

        RuleFor(x => x.Dto.SubjectId)
            .NotEmpty().WithMessage(ValidationMessages.SubjectIdRequired);

        RuleFor(x => x.Dto.ClassRoomId)
            .NotEmpty().WithMessage(ValidationMessages.ClassRoomIdRequired);
    }
}
