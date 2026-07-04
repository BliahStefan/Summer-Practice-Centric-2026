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
        private readonly IFilesService _filesService;

        public RecipeService(IRecipeRepository recipeRepository,IFilesService filesService)
        {
            _recipeRepository = recipeRepository;
            _filesService = filesService;
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            var recipeEntities = await _recipeRepository.GetAllRecipesAsync();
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

        public async Task<bool> UploadRecipeAsync(CreateRecipeRequest createRecipe)
        {
            var recipeModel = createRecipe.Adapt<Recipe>();
            if (recipeModel == null) return false;

            recipeModel.CreatedAt = DateTime.Now;
            recipeModel.Photos = await UploadRecipePhotosAsync(createRecipe.Photos);

            var recipeEntity = recipeModel.Adapt<RecipeEntity>();

            return await _recipeRepository.UploadRecipeAsync(recipeEntity);
        }

        public async Task<bool> EditRecipeAsync(EditRecipeRequest editRecipe)
        {

            var recipeEntity = await _recipeRepository.GetRecipeByIdAsync(editRecipe.Id);
            if (recipeEntity == null) return false;

            var recipeModel = recipeEntity.Adapt<Recipe>();

            foreach (var photoId in editRecipe.DeletedPhotos)
            {
                await _filesService.DeletePhotoAsync(photoId);
            }

            var extraPhotos = await UploadRecipePhotosAsync(editRecipe.ExtraPhotos);

            recipeModel.Photos.AddRange(extraPhotos);
            recipeEntity = recipeModel.Adapt<RecipeEntity>();

            return await _recipeRepository.EditRecipeAsync(recipeEntity);
        }

        public async Task<bool> DeleteRecipeAsync(Guid id)
        {
            return await _recipeRepository.DeleteRecipeAsync(id);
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
    }
}
