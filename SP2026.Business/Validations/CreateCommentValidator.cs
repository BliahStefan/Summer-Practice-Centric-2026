using FluentValidation;
using SP2026.Business.Models.Comments;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public class CreateCommentValidator : AbstractValidator<CreateCommentRequest>
    {
        public CreateCommentValidator() {
            RuleFor(x => x.Content)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(300)
                .WithMessage("Comments must be between 5 and 300 characters");

            RuleFor(x => x.RecipeId)
                .NotEmpty(); 
        }
    }
}
