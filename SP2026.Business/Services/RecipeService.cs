using Mapster;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Files;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;


namespace SP2026.Business.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly IIngredientRepository _ingredientRepository;
        private readonly IFilesService _filesService;

        public RecipeService(IRecipeRepository recipeRepository,IIngredientRepository ingredientRepository,IFilesService filesService)
        {
            _recipeRepository = recipeRepository;
            _ingredientRepository = ingredientRepository;
            _filesService = filesService;
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            var recipeEntities = await _recipeRepository.GetAllAsync();
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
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
            var recipeEntity = createRecipe.Adapt<RecipeEntity>();
            recipeEntity.CreatedAt = DateTime.UtcNow;

            recipeEntity =  await _recipeRepository.AddAsync(recipeEntity);
            if (recipeEntity == null) throw new Exception("Could not save recipe");

            var recipeModel = recipeEntity.Adapt<Recipe>();

            await NameRecipeIngredients(recipeModel);

            return recipeModel;
        }

        public async Task<Recipe> EditRecipeAsync(EditRecipeRequest editRecipe)
        {

            var recipeEntity = await _recipeRepository.GetByIdAsync(editRecipe.Id);
            if (recipeEntity == null) throw new Exception("Could not find recipe");

            editRecipe.Adapt(recipeEntity);

            foreach (var photoId in editRecipe.DeletedPhotos)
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
            await NameRecipeIngredients(recipeModel);
            return recipeModel;
        }

        public async Task<bool> DeleteRecipeAsync(Guid id)
        {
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

        private async Task<Dictionary<Guid,string>> GetIngredientLookupTableAsync()
        {
            var ingredients = await _ingredientRepository.GetAllAsync();
            Dictionary<Guid, string> nameLookup = new();
            foreach(var ingredient in ingredients)
            {
                nameLookup[ingredient.Id] = ingredient.Name;
            }
            return nameLookup;
        }

        private async Task NameRecipeIngredients(Recipe recipeModel)
        {
            var ingredientLookup = await GetIngredientLookupTableAsync();

            foreach (var ingredient in recipeModel.RecipeIngredients)
            {
                string ingredientName = string.Empty;
                if (ingredientLookup.TryGetValue(ingredient.IngredientId, out ingredientName))
                {
                    ingredient.Name = ingredientName;
                }
                else
                {
                    throw new Exception("Invalid ingredient id during lookup");
                }
            }
        }
    }
}
