using FluentValidation;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
namespace SP2026.WebApi.Validations
{
    public class CreateRecipeValidator : AbstractValidator<CreateRecipeRequest>
    {
        public CreateRecipeValidator()
        {
            
            RuleFor(x => x.RecipeName)
                .NotEmpty().WithMessage("Recipe name is required.")
                .MaximumLength(30).WithMessage("Recipe name cannot exceed 30 characters.");

            
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters long.");

           
            RuleFor(x => x.Difficulty)
                .InclusiveBetween(0, 2).WithMessage("Difficulty must be between 0 (Easy) and 2 (Hard).");

          
            RuleFor(x => x.Servings)
                .GreaterThan(0).WithMessage("Servings must be at least 1.");

           
            RuleFor(x => x.CookTime)
                .GreaterThan(0).WithMessage("Cook time must be greater than 0 minutes.");

           
            RuleFor(x => x.RecipeIngredients)
                .NotEmpty().WithMessage("You must add at least one ingredient to the recipe.");

           ;
        }
    }
}
