using FluentValidation;
using MySchool.Application.Common.Constants;

namespace MySchool.Application.Commands.Fees;

public class CreateFeeCommandValidator : AbstractValidator<CreateFeeCommand>
{
    public CreateFeeCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.PaidAmount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0");

        RuleFor(x => x.Dto.PaidDate)
            .NotEmpty().WithMessage("Paid date is required.");

        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(ValidationMessages.StudentIdRequired);

        RuleFor(x => x.Dto.CreatedById)
            .NotEmpty().WithMessage(ValidationMessages.IdRequired);

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage(ValidationMessages.DescriptionMaxLength);
    }
}
