using FluentValidation;
using SP2026.Business.Models.Auth;
namespace SP2026.WebApi.Validations
{
    public class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email address is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .Matches(@"^[a-zA-Z0-9!@#$%^&*,.?:|_-]+$").WithMessage("Email contains invalid characters."); 

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .Matches(@"^[a-zA-Z0-9!@#$%^&*,.?:|_-]+$").WithMessage("Password contains invalid characters.");
        }
    }
}
