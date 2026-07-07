using Mapster;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Auth;
using SP2026.Business.Models.Files;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.Text.Json;


namespace SP2026.Business.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly IIngredientRepository _ingredientRepository;
        private readonly IFilesService _filesService;
        private readonly IUserInfoService _userInfoService;

        public RecipeService(IRecipeRepository recipeRepository,IIngredientRepository ingredientRepository,IFilesService filesService,IUserInfoService userInfoService)
        {
            _recipeRepository = recipeRepository;
            _ingredientRepository = ingredientRepository;
            _filesService = filesService;
            _userInfoService = userInfoService;

        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            var recipeEntities = await _recipeRepository.GetAllAsync();
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
        }

        public async Task<Recipe?> GetRecipeByIdAsync(Guid id)
        {
            var recipeEntity = await _recipeRepository.GetByIdAsync(id);
            if (recipeEntity == null) return null;
            return recipeEntity.Adapt<Recipe>();

        }

        public async Task<List<Recipe>> GetRecipeByCategoryAsync(int categoryId)
        {
            var recipeEntities = await _recipeRepository.GetByCategoryAsync(categoryId);
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
        }

        public async Task<List<Recipe>> GetRecipeByCookTimeAsync(int cookTime)
        {
            var recipeEntities = await _recipeRepository.GetByCookTimeAsync(cookTime);
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
        }

        public async Task<List<Recipe>> GetRecipeByDifficultyAsync(int difficultyId)
        {
            var recipeEntities = await _recipeRepository.GetByDifficultyAsync(difficultyId);
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
        }

        public async Task<List<Recipe>> GetRecipeByUserIdAsync(Guid userId)
        {
            var recipeEntities = await _recipeRepository.GetByUserIdAsync(userId);
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
        }

        public async Task<Recipe> UploadRecipeAsync(CreateRecipeRequest createRecipe)
        {
            var userId = _userInfoService.GetCurrentUserId();

            var recipeEntity = createRecipe.Adapt<RecipeEntity>();
            recipeEntity.UserId = userId;
            recipeEntity.CreatedAt = DateTime.UtcNow;

            var ingredients = ExtractIngredients(createRecipe.RecipeIngredientsJSON);
            await ValidateIngredientList(ingredients);

            var recipePhotos = await UploadRecipePhotosAsync(createRecipe.Photos);

            var photoEntities = recipePhotos.Adapt<List<RecipePhotoEntity>>();

            recipeEntity.Photos = photoEntities;

            recipeEntity.RecipeIngredients = ingredients.Select(i => new RecipeIngredientEntity
            {
                IngredientId = i.IngredientId,
                Quantity = i.Quantity
            }).ToList();

            recipeEntity = await _recipeRepository.AddAsync(recipeEntity);

            if (recipeEntity == null) throw new Exception("Could not save recipe");

            var recipeModel = recipeEntity.Adapt<Recipe>();

            return recipeModel;
        }

        public async Task<Recipe> EditRecipeAsync(EditRecipeRequest editRecipe)
        {

            var recipeEntity = await _recipeRepository.GetByIdAsync(editRecipe.Id);
            if (recipeEntity == null) throw new Exception("Could not find recipe");

            editRecipe.Adapt(recipeEntity);

            var userId = _userInfoService.GetCurrentUserId();
            if (recipeEntity.UserId != userId) throw new UnauthorizedAccessException("You can not edit the recipes of other users");

            var addedIngredients = ExtractIngredients(editRecipe.AddedIngredientsJSON);
            await ValidateIngredientList(addedIngredients);

            var removedIngredients = ExtractGUID(editRecipe.RemovedIngredientsJSON);

            foreach(var toAdd in addedIngredients)
            {
                var existingIngredient = recipeEntity.RecipeIngredients.FirstOrDefault(i => i.IngredientId == toAdd.IngredientId);

                if (existingIngredient is not null)
                {
                    existingIngredient.Quantity = toAdd.Quantity;
                }
                else
                {
                    var recipeIngredientEntity = new RecipeIngredientEntity
                    {
                        IngredientId = toAdd.IngredientId,
                        Quantity = toAdd.Quantity
                    };
                    recipeEntity.RecipeIngredients.Add(recipeIngredientEntity);
                }
            }

            foreach(var toDelete in removedIngredients)
            {
                var existingIngredient = recipeEntity.RecipeIngredients.FirstOrDefault(i => i.IngredientId == toDelete);
                if (existingIngredient is not null) recipeEntity.RecipeIngredients.Remove(existingIngredient);
            }

            var deletedPhotos = ExtractGUID(editRecipe.DeletedPhotosJSON);

            foreach (var photoId in deletedPhotos)
            {
                await _filesService.DeletePhotoAsync(photoId);
                var photoToDelete = recipeEntity.Photos.FirstOrDefault(p => p.Id == photoId);
                if (photoToDelete == null) continue;
                recipeEntity.Photos.Remove(photoToDelete);
            }

            var extraPhotos = await UploadRecipePhotosAsync(editRecipe.ExtraPhotos);
            
            foreach(var photo in extraPhotos)
            {
                var photoEntity = photo.Adapt<RecipePhotoEntity>();
                recipeEntity.Photos.Add(photoEntity);
            }

            recipeEntity =  await _recipeRepository.UpdateAsync(recipeEntity);
            if (recipeEntity is null) throw new Exception("Could not save edited recipe");

            var recipeModel = recipeEntity.Adapt<Recipe>();
            return recipeModel;
        }

        public async Task<bool> DeleteRecipeAsync(Guid id)
        {
            var recipeEntity = await _recipeRepository.GetByIdAsync(id);

            if (recipeEntity is null) throw new Exception("Recipe does not exist");
            if (recipeEntity.UserId != _userInfoService.GetCurrentUserId()) throw new UnauthorizedAccessException("Can not delete recipes you dont own");

            return await _recipeRepository.DeleteAsync(id);
        }

        private async Task<List<RecipePhoto>> UploadRecipePhotosAsync(List<IFormFile> files)
        {
            List<RecipePhoto> recipePhotos = new List<RecipePhoto>();
            foreach(var file in files)
            {
                var photo = await _filesService.UploadAsync(file);
                recipePhotos.Add(photo);
            }
            return recipePhotos;
        }

        private List<Ingredient> ExtractIngredients(string recipeIngredients)
        {
            //for some reason it doesnt place the []
            if(!recipeIngredients.StartsWith("[") || !recipeIngredients.EndsWith("]")) recipeIngredients = $"[{recipeIngredients}]";

            var ingredients = JsonSerializer.Deserialize<List<Ingredient>>(
               recipeIngredients,
               new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
           ) ?? new List<Ingredient>();

            return ingredients;
            
        }

        private async Task ValidateIngredientList(List<Ingredient> ingredients)
        {
            var ingredientList = await _ingredientRepository.GetAllAsync();

            if (ingredientList is null) throw new Exception("Could not fetch ingredient list");

            var validIngredientIds = ingredientList.Select(i => i.Id).ToHashSet();
            foreach (var ingredient in ingredients)
            {
                if (!validIngredientIds.Contains(ingredient.IngredientId))
                    throw new Exception("Invalid ingredient id");
            }
        }

        private List<Guid> ExtractGUID(string guidString)
        {
            if (guidString == string.Empty || guidString.Length == 0) return new List<Guid>();
            var guids = JsonSerializer.Deserialize<List<Guid>>(
              guidString,
              new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
          ) ?? new List<Guid>();
            return guids;
        }


    }
}
