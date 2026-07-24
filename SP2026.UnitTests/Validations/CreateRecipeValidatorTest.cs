using FluentValidation.TestHelper;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Infrastructure.Enums;
using SP2026.WebApi.Validations;
using System.Collections.Generic;
using Xunit;

namespace SP2026.UnitTest.Validations
{
    public class CreateRecipeValidatorTest
    {
        private readonly CreateRecipeValidator _sut;

        public CreateRecipeValidatorTest()
        {
            _sut = new CreateRecipeValidator();
        }

        private CreateRecipeRequest GetValidRequest()
        {
            return new CreateRecipeRequest
            {
                RecipeName = "Valid Recipe Name",
                Instructions = new string('A', 105), 
                Difficulty = 1,
                Category = 1, 
                Servings = 2,
                CookTime = 30,
                PrepTime = 15,
                RecipeIngredients = new List<AddIngredient>
                {
                    new AddIngredient { MeasurementUnit = 1, Quantity = 100 }
                }
            };
        }

        [Fact]
        public void When_RequestIsValid_Expect_NotHavingValidationErrors()
        {
            var request = GetValidRequest();

            var result = _sut.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void When_RecipeNameIsEmpty_Expect_HavingValidationError(string name)
        {
            var request = GetValidRequest();
            request.RecipeName = name;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.RecipeName)
                  .WithErrorMessage("Recipe name is required.");
        }

        [Fact]
        public void When_RecipeNameIsTooLong_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.RecipeName = new string('A', 31);

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.RecipeName)
                  .WithErrorMessage("Recipe name cannot exceed 30 characters.");
        }

        [Fact]
        public void When_InstructionsAreEmpty_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.Instructions = "";

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Instructions)
                  .WithErrorMessage("Instructions are required.");
        }

        [Fact]
        public void When_InstructionsAreTooShort_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.Instructions = new string('A', 99);

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Instructions)
                  .WithErrorMessage("Instructions must be at least 100 characters long.");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void When_DifficultyIsOutOfRange_Expect_HavingValidationError(int difficulty)
        {
            var request = GetValidRequest();
            request.Difficulty = difficulty;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Difficulty)
                  .WithErrorMessage("Difficulty must be between 0 (Easy) and 2 (Hard).");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(9999)] 
        public void When_CategoryIsOutOfRange_Expect_HavingValidationError(int category)
        {
            var request = GetValidRequest();
            request.Category = category;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Category)
                  .WithErrorMessage("Invalid category value");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void When_ServingsAreInvalid_Expect_HavingValidationError(int servings)
        {
            var request = GetValidRequest();
            request.Servings = servings;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Servings)
                  .WithErrorMessage("Servings must be at least 1.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void When_CookTimeIsInvalid_Expect_HavingValidationError(int cookTime)
        {
            var request = GetValidRequest();
            request.CookTime = cookTime;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.CookTime)
                  .WithErrorMessage("Cook time must be greater than 0 minutes.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void When_PrepTimeIsInvalid_Expect_HavingValidationError(int prepTime)
        {
            var request = GetValidRequest();
            request.PrepTime = prepTime;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.PrepTime)
                  .WithErrorMessage("Cook time must be greater than 0 minutes");
        }

        [Fact]
        public void When_RecipeIngredientsListIsEmpty_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.RecipeIngredients = new List<AddIngredient>(); 

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.RecipeIngredients.Count)
                  .WithErrorMessage("You must add at least one ingredient to your recipe");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(9999)] 
        public void When_IngredientMeasurementUnitIsInvalid_Expect_HavingValidationError(int unit)
        {
            var request = GetValidRequest();
            request.RecipeIngredients = new List<AddIngredient>
            {
                new AddIngredient { MeasurementUnit = unit, Quantity = 10 }
            };

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor("RecipeIngredients[0]")
                  .WithErrorMessage("Invalid measurement unit number");
        }

        [Fact]
        public void When_IngredientQuantityIsNegative_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.RecipeIngredients = new List<AddIngredient>
            {
                new AddIngredient { MeasurementUnit = 1, Quantity = -5 }
            };

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor("RecipeIngredients[0]")
                  .WithErrorMessage("Quantity must be a positive number");
        }
    }
}