using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Announcements;

public class UpdateAnnouncementCommandValidator : AbstractValidator<UpdateAnnouncementCommand>
{
    public UpdateAnnouncementCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Title)
            .MaximumLength(200).WithMessage(ValidationMessages.TitleMaxLength);

        RuleFor(x => x.Dto.Content)
            .MaximumLength(500).WithMessage(ValidationMessages.DescriptionMaxLength);
    }
}
