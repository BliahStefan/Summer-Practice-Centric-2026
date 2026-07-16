using FluentValidation;
using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserValidator() 
        {
            RuleFor(x => x.UserId).NotEmpty();

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required.")
                .Length(3, 20).WithMessage("Username must be between 3 and 20 characters.");
        }
    }
}
