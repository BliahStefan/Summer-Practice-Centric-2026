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
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one number.")
                .Matches(@"[!@#$%^&*,.?:|_-]").WithMessage("Password must contain at least one special character.")
                .Matches(@"^[a-zA-Z0-9!@#$%^&*,.?:|_-]+$").WithMessage("Password contains invalid characters.");
        }
    }
}
