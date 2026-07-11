using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.GradeRecords;

public class UpdateGradeRecordCommandValidator : AbstractValidator<UpdateGradeRecordCommand>
{
    public UpdateGradeRecordCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Mark)
            .InclusiveBetween(0, 100).WithMessage(ValidationMessages.MarkRange);

        RuleFor(x => x.Dto.TermNumber)
            .InclusiveBetween(1, 2).WithMessage(ValidationMessages.TermNumberRange);

        RuleFor(x => x.Dto.GradeId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);
    }
}
