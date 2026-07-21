using FluentValidation;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Infrastructure.Enums;
namespace SP2026.WebApi.Validations
{
    public class CreateRecipeValidator : AbstractValidator<CreateRecipeRequest>
    {
        public CreateRecipeValidator()
        {
            
            RuleFor(x => x.RecipeName)
                .NotEmpty().WithMessage("Recipe name is required.")
                .MaximumLength(30).WithMessage("Recipe name cannot exceed 30 characters.");

            
            RuleFor(x => x.Instructions)
                .NotEmpty().WithMessage("Instructions are required.")
                .MinimumLength(100).WithMessage("Instructions must be at least 100 characters long.");

           
            RuleFor(x => x.Difficulty)
                .InclusiveBetween(0, 2).WithMessage("Difficulty must be between 0 (Easy) and 2 (Hard).");

            RuleFor(x => x.Category)
                .InclusiveBetween(0, (int)Enum.GetValues(typeof(Category)).Cast<Category>().Max()).WithMessage("Invalid category value");
          
            RuleFor(x => x.Servings)
                .GreaterThan(0).WithMessage("Servings must be at least 1.");

           
            RuleFor(x => x.CookTime)
                .GreaterThan(0).WithMessage("Cook time must be greater than 0 minutes.");

            RuleFor(x => x.PrepTime)
                .GreaterThan(0).WithMessage("Cook time must be greater than 0 minutes");

            RuleFor(x => x.RecipeIngredients.Count)
                .GreaterThan(0).WithMessage("You must add at least one ingredient to your recipe");

            RuleForEach(x => x.RecipeIngredients)
                .Must(i => i.MeasurementUnit <= (int)Enum.GetValues(typeof(MeasurementUnit)).Cast<MeasurementUnit>().Max() && i.MeasurementUnit >= 0)
                .WithMessage("Invalid measurement unit number");

            RuleForEach(x => x.RecipeIngredients)
               .Must(i => i.Quantity >= 0)
               .WithMessage("Quantity must be a positive number");
        }
    }
}
