using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class CreateAssignmentSubmissionCommandValidator : AbstractValidator<CreateAssignmentSubmissionCommand>
{
    public CreateAssignmentSubmissionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.AssignmentId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);

        RuleFor(x => x.Dto.CreatedById)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);
    }
}
