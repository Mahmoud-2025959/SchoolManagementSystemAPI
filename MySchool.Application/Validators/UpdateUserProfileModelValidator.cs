using FluentValidation;
using MySchool.Application.DTO.AuthDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Validators
{

    public class UpdateUserProfileModelValidator : AbstractValidator<UpdateUserProfileModel>
    {
        public UpdateUserProfileModelValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters");

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Email is required");

            //RuleFor(x => x.UserId)
            //    .NotEmpty();
        }
    }
}
