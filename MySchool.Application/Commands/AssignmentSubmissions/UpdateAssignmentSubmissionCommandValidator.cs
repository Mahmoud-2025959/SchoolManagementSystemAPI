using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class UpdateAssignmentSubmissionCommandValidator : AbstractValidator<UpdateAssignmentSubmissionCommand>
{
    public UpdateAssignmentSubmissionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);
    }
}
