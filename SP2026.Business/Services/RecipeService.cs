using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Auth;
using SP2026.Business.Models.Files;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.Text.Json;


namespace SP2026.Business.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly IIngredientService _ingredientService;
        private readonly IUserInfoService _userInfoService;
        private readonly IValidator<CreateRecipeRequest> _createValidator;
        private readonly IValidator<EditRecipeRequest> _editValidator;

        public RecipeService(IRecipeRepository recipeRepository,IIngredientService ingredientRepository,IUserInfoService userInfoService,
            IValidator<CreateRecipeRequest> createValidator, IValidator<EditRecipeRequest> editValidator)
        {
            _recipeRepository = recipeRepository;
            _ingredientService = ingredientRepository;
            _userInfoService = userInfoService;
            _createValidator = createValidator;
            _editValidator = editValidator;
        }

        public IQueryable<RecipeListDTO> GetAllRecipesQueryable()
        {
            return _recipeRepository
                 .GetAllQueryable()
                 .ProjectToType<RecipeListDTO>();
        }

        public async Task<RecipeDetailDTO?> GetByIdAsync(Guid id)
        {
            var recipe = await _recipeRepository.GetByIdAsync(id);

            if(recipe == null)
            {
                return null;
            }

            return recipe.Adapt<RecipeDetailDTO>();
        }

        public async Task<RecipeDetailDTO> UploadRecipeAsync(CreateRecipeRequest createRecipe)
        {
            _createValidator.ValidateAndThrow(createRecipe); 
            

            var userId = _userInfoService.GetCurrentUserId();

            var recipeEntity = createRecipe.Adapt<RecipeEntity>();
            recipeEntity.UserId = userId;
            recipeEntity.CreatedAt = DateTime.UtcNow;

            var ingredients = createRecipe.RecipeIngredients;
            var ingredientsId = ingredients.Select(i => i.IngredientId).ToList();
            await _ingredientService.ValidateIngredientIdsAsync(ingredientsId);

            recipeEntity.RecipeIngredients = ingredients.Select(i => new RecipeIngredientEntity
            {
                IngredientId = i.IngredientId,
                Quantity = i.Quantity,
                MeasurementUnit = (MeasurementUnit)i.MeasurementUnit
            }).ToList();

            recipeEntity = await _recipeRepository.AddAsync(recipeEntity);

            if (recipeEntity == null) throw new DBFetchException("Could not save recipe");

            var recipeModel = recipeEntity.Adapt<RecipeDetailDTO>();

            return recipeModel;
        }

        public async Task<RecipeDetailDTO> EditRecipeAsync(EditRecipeRequest editRecipe)
        {
            _editValidator.ValidateAndThrow(editRecipe);

            var recipeEntity = await _recipeRepository.GetByIdAsync(editRecipe.Id);
            if (recipeEntity == null) throw new Exception("Could not find recipe");

            editRecipe.Adapt(recipeEntity);

            var userId = _userInfoService.GetCurrentUserId();
            var isAdmin = _userInfoService.IsAdmin();
            if (recipeEntity.UserId != userId && !isAdmin) throw new UnauthorizedException("You can not edit the recipes of other users");

            var addedIngredients = editRecipe.AddedIngredients;

            var addedIngredientsId = addedIngredients.Select(id => id.IngredientId).ToList();
            await _ingredientService.ValidateIngredientIdsAsync(addedIngredientsId);

            var removedIngredients = editRecipe.RemovedIngredients;

            foreach(var toAdd in addedIngredients)
            {
                var existingIngredient = recipeEntity.RecipeIngredients.FirstOrDefault(i => i.IngredientId == toAdd.IngredientId);

                if (existingIngredient is not null)
                {
                    existingIngredient.Quantity = toAdd.Quantity;
                    existingIngredient.MeasurementUnit = (MeasurementUnit)toAdd.MeasurementUnit;
                }
                else
                {
                    var recipeIngredientEntity = new RecipeIngredientEntity
                    {
                        IngredientId = toAdd.IngredientId,
                        Quantity = toAdd.Quantity,
                        MeasurementUnit = (MeasurementUnit)toAdd.MeasurementUnit
                    };
                    recipeEntity.RecipeIngredients.Add(recipeIngredientEntity);
                }
            }

            foreach(var toDelete in removedIngredients)
            {
                var existingIngredient = recipeEntity.RecipeIngredients.FirstOrDefault(i => i.IngredientId == toDelete);
                if (existingIngredient is not null) recipeEntity.RecipeIngredients.Remove(existingIngredient);
            }

            recipeEntity =  await _recipeRepository.UpdateAsync(recipeEntity);
            if (recipeEntity is null) throw new DBUpdateException("Could not save edited recipe");

            var recipeModel = recipeEntity.Adapt<RecipeDetailDTO>();
            return recipeModel;
        }

        public async Task<bool> DeleteRecipeAsync(Guid id)
        {
            var recipeEntity = await _recipeRepository.GetByIdAsync(id);

            if (recipeEntity is null) throw new ElementNotFoundException("Recipe does not exist");
            var isAdmin = _userInfoService.IsAdmin();
            if (recipeEntity.UserId != _userInfoService.GetCurrentUserId() && !isAdmin) throw new UnauthorizedException("Can not delete recipes you don't own");

            return await _recipeRepository.DeleteAsync(id);
        }

       
    }
}
