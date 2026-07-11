using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Subjects;

public class UpdateSubjectCommandValidator : AbstractValidator<UpdateSubjectCommand>
{
    public UpdateSubjectCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.NameMaxLength);

        RuleFor(x => x.Dto.Description)
            .NotEmpty().WithMessage(ValidationMessages.ContentRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.DescriptionMaxLength);
    }
}
