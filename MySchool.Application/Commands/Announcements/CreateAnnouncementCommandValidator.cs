using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Announcements;

public class CreateAnnouncementCommandValidator : AbstractValidator<CreateAnnouncementCommand>
{
    public CreateAnnouncementCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired)
            .MaximumLength(200).WithMessage(ValidationMessages.TitleMaxLength);

        RuleFor(x => x.Dto.Content)
            .NotEmpty().WithMessage(ValidationMessages.ContentRequired);
    }
}
