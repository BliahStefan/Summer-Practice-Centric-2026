using FluentValidation;
using SP2026.Business.Models.Comments;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public class EditCommentValidator : AbstractValidator<EditCommentRequest>
    {
        public EditCommentValidator() 
        {
            RuleFor(x => x.Content)
                .NotEmpty()
                .MinimumLength(5)
                .MaximumLength(300)
                .WithMessage("Comments must be between 5 and 300 characters");

            RuleFor(x => x.CommentId)
                .NotEmpty();

        }
    }
}
