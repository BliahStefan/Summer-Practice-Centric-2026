using Mapster;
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

        public RecipeService(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            var recipeEntities = await _recipeRepository.GetAllRecipesAsync();
            var recipies = recipeEntities.Adapt<List<Recipe>>();
            return recipies;
        }

        public async Task<List<Recipe>> GetRecipeByCategoryAsync(Guid categoryId)
        {
            var recipeEntities = await _recipeRepository.GetByCategoryAsync((int)categoryId);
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
            var recipeEntity = createRecipe.Adapt<RecipeEntity>();
            //add date of upload or let db do it?
            return await _recipeRepository.UploadRecipeAsync(recipeEntity);
        }

        public async Task<bool> DeleteRecipeAsync(Guid id)
        {
            return await _recipeRepository.DeleteRecipeAsync(id);
        }

        public async Task<bool> EditRecipeAsync(EditRecipeRequest editRecipe)
        {
            var recipeEntity = editRecipe.Adapt<RecipeEntity>();
            return await _recipeRepository.EditRecipeAsync(recipeEntity);
        }
    }
}
