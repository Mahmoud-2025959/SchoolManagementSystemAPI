using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.GradeRecords;

public class CreateGradeRecordCommandValidator : AbstractValidator<CreateGradeRecordCommand>
{
    public CreateGradeRecordCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);

        RuleFor(x => x.Dto.SubjectId)
            .NotEmpty().WithMessage(ValidationMessages.SubjectIdRequired);

        RuleFor(x => x.Dto.Mark)
            .InclusiveBetween(0, 100).WithMessage(ValidationMessages.MarkRange);

        RuleFor(x => x.Dto.TermNumber)
            .InclusiveBetween(1, 2).WithMessage(ValidationMessages.TermNumberRange);

        RuleFor(x => x.Dto.GradeId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.CreatedById)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);
    }
}
