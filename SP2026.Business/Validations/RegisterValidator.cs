using FluentValidation;
using SP2026.Business.Models.Auth;
namespace SP2026.WebApi.Validations
{
    public class RegisterValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterValidator()
        {
            
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required.")
                .Length(3,20).WithMessage("Username must be between 3 and 20 characters.")
                .Matches(@"^[a-zA-Z0-9!@#$%^&*,.?:|]+$").WithMessage("Username contains invalid characters.");


            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email address is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .Matches(@"^[a-zA-Z0-9!@#$%^&*,.?:|]+$").WithMessage("Email contains invalid characters."); 


            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(10).WithMessage("Password must be at least 10 characters long.")
                .Matches(@"^[a-zA-Z0-9!@#$%^&*,.?:|]+$").WithMessage("Password contains invalid characters.");
        }
    }
   }
