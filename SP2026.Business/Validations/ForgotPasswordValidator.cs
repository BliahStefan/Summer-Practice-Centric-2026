using FluentValidation;
using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordRequest>
    {
        public ForgotPasswordValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email address is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
